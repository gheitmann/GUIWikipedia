#!/usr/bin/env python3
"""Patch stock MediaPortal skins for the patched GUIWikipedia control type.

The patched plugin binds control 5 as GUITextScrollUpControl. Stock skins use a
plain label, or leave the control commented out. Only the control whose
description is "Image description" is changed; other controls with the same ID
in a skin are left untouched.
"""

import argparse
import pathlib
import re

CONTROL = re.compile(r"<control\b[^>]*>.*?</control>", re.IGNORECASE | re.DOTALL)
COMMENTED_CONTROL = re.compile(
    r"<!--\s*control\b[^>]*>.*?</control\s*-->", re.IGNORECASE | re.DOTALL
)


def has_id(block, control_id):
    return re.search(r"<id>\s*%d\s*</id>" % control_id, block, re.IGNORECASE) is not None


def has_description(block, text):
    return (
        re.search(
            r"<description>\s*%s\s*</description>" % re.escape(text),
            block,
            re.IGNORECASE,
        )
        is not None
    )


def ensure_geometry(block, default_width=1000, default_height=80):
    if "<width>" not in block:
        block = block.replace(
            "</control>", "  <width>%d</width>\n    </control>" % default_width
        )
    if "<height>" not in block:
        block = block.replace(
            "</control>", "  <height>%d</height>\n    </control>" % default_height
        )
    if "<scrollStartDelaySec>" not in block:
        block = block.replace(
            "</control>",
            "  <scrollStartDelaySec>10</scrollStartDelaySec>\n    </control>",
        )
    return block


def patch(path):
    path = pathlib.Path(path)
    text = path.read_text(encoding="utf-8-sig")
    is_dwhd = "defaultwidehd" in str(path).lower()

    def patch_commented(match):
        block = match.group(0)
        if has_id(block, 5) and has_description(block, "Image description"):
            if is_dwhd:
                return """<control>
      <description>Image description</description>
      <type>textboxscrollup</type>
      <id>5</id>
      <posX>600</posX>
      <posY>150</posY>
      <width>1200</width>
      <height>90</height>
      <visible>no</visible>
      <label>Image description</label>
      <font>font10</font>
      <align>left</align>
      <textcolor>ffffffff</textcolor>
      <scrollStartDelaySec>10</scrollStartDelaySec>
    </control>"""
        if has_id(block, 4) and has_description(block, "Article title/searchterm"):
            if is_dwhd:
                return """<control>
      <description>Article title/searchterm</description>
      <type>label</type>
      <id>4</id>
      <posX>600</posX>
      <posY>110</posY>
      <width>1200</width>
      <visible>no</visible>
      <label>Article title/searchterm</label>
      <font>Menutitle</font>
      <align>left</align>
      <textcolor>ff00bfff</textcolor>
    </control>"""
        return block

    text = COMMENTED_CONTROL.sub(patch_commented, text)

    def patch_active(match):
        block = match.group(0)
        if not has_id(block, 5) or not has_description(block, "Image description"):
            return block
        block = re.sub(
            r"<type>\s*label\s*</type>",
            "<type>textboxscrollup</type>",
            block,
            flags=re.IGNORECASE,
        )
        return ensure_geometry(block)

    text = CONTROL.sub(patch_active, text)
    path.write_text(text, encoding="utf-8")
    print("patched", path)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("files", nargs="+")
    args = parser.parse_args()
    for path in args.files:
        patch(path)


if __name__ == "__main__":
    main()

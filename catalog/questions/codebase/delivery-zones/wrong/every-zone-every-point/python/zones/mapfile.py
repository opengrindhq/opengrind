"""Reads the zone file the operations team's map tool exports.

One zone per line: its id, then its corners as x,y pairs in kilometres, split by spaces:

    old-town   0,0 0.8,0 0.8,0.6 0,0.6
    harbour    1.25,-0.4 2.5,-0.4 2.5,0.75

A coordinate has at most three places after the point, since the map is kept in whole metres.
Blank lines and lines starting with '#' are skipped.
"""
import re

from zones.checks import ZoneError

KILOMETRES = re.compile(r"([+-]?)(\d+)(?:\.(\d{1,3}))?")


def metres(text):
    """A coordinate in kilometres, such as '-1.25', as whole metres: -1250."""
    found = KILOMETRES.fullmatch(text)
    if not found:
        raise ZoneError(f"not a coordinate: {text!r}")
    sign, whole, fraction = found.groups()
    value = int(whole) * 1000 + int((fraction or "").ljust(3, "0"))
    return -value if sign == "-" else value


def read_zones(text):
    """[(zone id, corners)] in the order the file lists them, corners as [x, y] in metres."""
    zones = []
    for number, line in enumerate(text.splitlines(), start=1):
        line = line.strip()
        if not line or line.startswith("#"):
            continue
        zone_id, *pairs = line.split()
        corners = []
        for pair in pairs:
            x, comma, y = pair.partition(",")
            if not comma:
                raise ZoneError(f"line {number}: a corner is x,y, not {pair!r}")
            try:
                corners.append([metres(x), metres(y)])
            except ZoneError as e:
                raise ZoneError(f"line {number}: {e}") from None
        zones.append((zone_id, corners))
    return zones

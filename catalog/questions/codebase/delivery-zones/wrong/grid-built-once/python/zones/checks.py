"""What a zone has to look like before the service takes it.

Zones come from the operations team's map tool, which has sent half-drawn shapes before. A
zone that fails a check is turned away with a ZoneError, and the zones already known stay as
they were.
"""
import re

from zones.geometry import twice_area

LIMIT = 1_000_000  # metres from the centre, in any direction
ZONE_ID = re.compile(r"[a-z0-9]+(?:-[a-z0-9]+)*")


class ZoneError(ValueError):
    pass


def check_zone(zone_id, corners, known):
    """Raises ZoneError when the zone can't be taken. `known` holds the ids already in use."""
    if not ZONE_ID.fullmatch(zone_id):
        raise ZoneError(f"not a zone id: {zone_id!r}")
    if zone_id in known:
        raise ZoneError(f"zone {zone_id} already exists")
    if len(corners) < 3:
        raise ZoneError(f"zone {zone_id} has {len(corners)} corners; it needs at least 3")
    for corner in corners:
        if len(corner) != 2 or not all(isinstance(v, int) for v in corner):
            raise ZoneError(f"zone {zone_id}: a corner is two integers, not {corner!r}")
        if abs(corner[0]) > LIMIT or abs(corner[1]) > LIMIT:
            raise ZoneError(f"zone {zone_id}: corner {corner!r} is outside the map")
    for a, b in zip(corners, corners[1:]):
        if tuple(a) == tuple(b):
            raise ZoneError(f"zone {zone_id}: corner {tuple(a)} twice in a row")
    if tuple(corners[0]) == tuple(corners[-1]):
        raise ZoneError(f"zone {zone_id}: the first corner is repeated at the end")
    if twice_area(corners) == 0:
        raise ZoneError(f"zone {zone_id} encloses nothing")

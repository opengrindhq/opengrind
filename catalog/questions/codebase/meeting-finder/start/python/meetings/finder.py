"""Finding time that suits a whole group."""
from . import intervals


def group_free(persons, lo, hi):
    """The times in [lo, hi) when every one of the persons is working and not busy, in time order."""
    free = None
    for person in persons:
        theirs = person.free(lo, hi)
        free = theirs if free is None else intervals.intersect(free, theirs)
        if not free:
            return []
    return free or []


def first_fit(windows, minutes):
    """The start of the first window that has room for a meeting of this many minutes, or None."""
    for start, end in windows:
        if end - start > minutes:
            return start
    return None


def earliest(persons, minutes, lo, hi):
    """The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi."""
    return first_fit(group_free(persons, lo, hi), minutes)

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
        if end - start >= minutes:
            return start
    return None


def earliest(persons, minutes, lo, hi):
    """The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi."""
    return first_fit(group_free(persons, lo, hi), minutes)

def earliest_quorum(persons, need, minutes, lo, hi):
    """The earliest start in [lo, hi) of a meeting of this many minutes, ending by hi, that at least `need` of the
    persons can make, each of them free for the whole meeting.

    A person free from s to e can start the meeting at any minute from s to e - minutes. Those stretches of possible
    starts never overlap for one person, so counting them across people counts who can make a meeting at that start.
    """
    if need > len(persons):
        return None
    steps = []
    for person in persons:
        for start, end in person.free(lo, hi):
            if end - start >= minutes:
                steps.append((start, 1))
                steps.append((end - minutes + 1, -1))
    steps.sort()
    count = 0
    for time, step in steps:
        count += step
        if count >= need:
            return time
    return None

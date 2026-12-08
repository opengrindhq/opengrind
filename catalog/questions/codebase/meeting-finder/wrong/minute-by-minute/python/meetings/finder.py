"""Finding time that suits a whole group, or enough of it."""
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


def earliest(persons, minutes, lo, hi):
    """The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi."""
    run = 0
    for t in range(lo, hi):
        if all(person.next_free(t) == t for person in persons):
            run += 1
            if run == minutes:
                return t - minutes + 1
        else:
            run = 0
    return None

def earliest_quorum(persons, need, minutes, lo, hi):
    """The earliest start in [lo, hi) of a meeting of this many minutes, ending by hi, that at least `need` of the
    persons can make, each of them free for the whole meeting.

    A person free from s to e can start the meeting at any minute from s to e - minutes. Those stretches of possible
    starts never overlap for one person, so counting them across people counts who can make a meeting at that start.
    """
    if need > len(persons):
        return None
    for t in range(lo, hi - minutes + 1):
        able = sum(1 for person in persons if person.next_free(t) == t and person.free_until(t) - t >= minutes)
        if able >= need:
            return t
    return None

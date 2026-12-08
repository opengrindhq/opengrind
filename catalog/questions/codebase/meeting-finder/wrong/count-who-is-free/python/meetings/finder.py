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
    """The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi.

    It jumps instead of stepping: everyone's next free minute, then the first minute any of them stops being free.
    Each jump passes at least one busy time or the end of someone's working day.
    """
    t = lo
    while t + minutes <= hi:
        settled = False
        while not settled and t + minutes <= hi:
            settled = True
            for person in persons:
                moved = person.next_free(t)
                if moved != t:
                    t, settled = moved, False
        if t + minutes > hi:
            return None
        end = min(person.free_until(t) for person in persons)
        if end - t >= minutes:
            return t
        t = end
    return None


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
            steps.append((start, 1))
            steps.append((end, -1))
    steps.sort()
    count, run_start, k = 0, None, 0
    while k < len(steps):
        time = steps[k][0]
        if run_start is not None and time - run_start >= minutes:
            return run_start
        while k < len(steps) and steps[k][0] == time:
            count += steps[k][1]
            k += 1
        if count >= need:
            run_start = time if run_start is None else run_start
        else:
            run_start = None
    return None

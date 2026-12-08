from bisect import bisect_left


def earliest_day(s: str, t: str) -> int:
    n = len(s)
    spots = {}
    for i, ch in enumerate(s):
        spots.setdefault(ch, []).append(i)
    cur = -1  # absolute position of the last matched letter
    for ch in t:
        places = spots.get(ch)
        if places is None:
            return -1
        copy, r = divmod(cur + 1, n)
        k = bisect_left(places, r)
        if k < len(places):
            cur = copy * n + places[k]
        else:
            cur = (copy + 1) * n + places[0]
    return cur // n + 1

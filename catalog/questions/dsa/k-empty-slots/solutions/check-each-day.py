def k_empty_slots(bulbs: list[int], k: int) -> int:
    n = len(bulbs)
    lit = [False] * (n + 1)  # lit[p]: is lamp p on? place 0 is unused
    for day, lamp in enumerate(bulbs, 1):
        lit[lamp] = True
        stop = 0  # the first lit lamp after the left end, once a pair is checked
        for partner in (lamp - k - 1, lamp + k + 1):
            if partner < 1 or partner > n or not lit[partner]:
                continue
            left, right = min(lamp, partner), max(lamp, partner)
            stop = left + 1
            while not lit[stop]:
                stop += 1
            if stop == right:
                return day  # every lamp between them is dark
    return -1

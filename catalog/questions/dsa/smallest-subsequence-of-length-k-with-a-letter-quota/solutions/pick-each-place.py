def smallest_subsequence(s: str, k: int, letter: str, repetition: int) -> str:
    n = len(s)
    spots = [i for i, c in enumerate(s) if c == letter]  # where the copies of letter stand
    picks: list[str] = []
    got = 0  # copies of letter picked so far
    start = 0  # the first position this place may use
    for place in range(k):
        after = k - place - 1  # places still to fill after this one
        owed = repetition - got  # copies the quota still needs
        room = n - after - 1  # a pick past here leaves too few characters
        last = room
        if owed > 0:
            last = min(last, spots[len(spots) - owed])  # a pick past here leaves too few copies
        best = -1
        for i in range(start, last + 1):
            if owed > after and s[i] != letter:
                continue  # every place left must hold letter
            if best == -1 or s[i] < s[best]:
                best = i
        picks.append(s[best])
        if s[best] == letter:
            got += 1
        start = best + 1
    return "".join(picks)

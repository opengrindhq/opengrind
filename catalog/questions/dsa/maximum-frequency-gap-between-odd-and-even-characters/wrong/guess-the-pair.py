from itertools import accumulate


def max_difference(s: str, k: int) -> int:
    # Wrong on purpose: guesses one pair from the whole string, the digit that appears most often and the one
    # that appears least often, and sweeps only that pair. The sweep itself is right.
    n = len(s)
    present = sorted(set(s), key=s.count)
    a, b = present[-1], present[0]
    # ca[i] and cb[i] count a and b in s[:i], and ahead[i] is how far a is ahead of b there.
    ca = list(accumulate([int(ch == a) for ch in s], initial=0))
    cb = list(accumulate([int(ch == b) for ch in s], initial=0))
    ahead = [x - y for x, y in zip(ca, cb)]
    never = float("inf")
    best = -never
    # lowest[state] is the least ahead[i] over the starts filed under that state, and where[state] is that start.
    lowest = [never] * 4
    where = [-1] * 4
    for j in range(k, n + 1):
        i = j - k
        start_state = (ca[i] & 1) * 2 + (cb[i] & 1)
        if ahead[i] < lowest[start_state]:
            lowest[start_state] = ahead[i]
            where[start_state] = i
        need = (1 - (ca[j] & 1)) * 2 + (cb[j] & 1)
        before = lowest[need]
        start = where[need]
        if before < never:
            gap = ahead[j] - before
            best = max(best, gap)
    return best

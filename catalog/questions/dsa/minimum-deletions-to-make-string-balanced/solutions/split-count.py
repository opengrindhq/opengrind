def minimum_deletions(s: str) -> int:
    n = len(s)
    best = n
    for split in range(n + 1):
        # Before the split only a's may stay, and from the split on only b's may stay.
        b_left = 0
        a_right = 0
        for i in range(n):
            if i < split and s[i] == "b":
                b_left += 1
            if i >= split and s[i] == "a":
                a_right += 1
        cost = b_left + a_right
        best = min(best, cost)
    return best

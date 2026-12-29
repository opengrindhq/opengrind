def can_break(x: str, y: str) -> bool:
    # Can x, rearranged, be level with or later than y at every position?
    used = [False] * len(x)
    for i in range(len(y)):
        best = -1  # the earliest unused letter of x that is not earlier than y[i]
        for j in range(len(x)):
            if not used[j] and x[j] >= y[i] and (best == -1 or x[j] < x[best]):
                best = j
        if best == -1:
            return False
        used[best] = True
    return True


def check_if_can_break(s1: str, s2: str) -> bool:
    return can_break(s1, s2) or can_break(s2, s1)

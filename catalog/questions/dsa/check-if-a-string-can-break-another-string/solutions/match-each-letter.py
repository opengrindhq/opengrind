def check_if_can_break(s1: str, s2: str) -> bool:
    # Can x, rearranged, be level with or later than y at every position? Try both directions.
    for x, y in ((s1, s2), (s2, s1)):
        used = [False] * len(x)
        matched = 0
        for i in range(len(y)):
            best = -1  # the earliest unused letter of x that is not earlier than y[i]
            for j in range(len(x)):
                if not used[j] and x[j] >= y[i] and (best == -1 or x[j] < x[best]):
                    best = j
            if best == -1:
                break
            used[best] = True
            matched += 1
        if matched == len(y):
            return True
    return False

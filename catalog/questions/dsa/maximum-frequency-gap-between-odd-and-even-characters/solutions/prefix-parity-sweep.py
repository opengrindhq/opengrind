def max_difference(s: str, k: int) -> int:
    n = len(s)
    # counts[c][i] is how many times digit c appears in s[:i].
    counts = []
    for c in "01234":
        row = [0] * (n + 1)
        for i, ch in enumerate(s):
            row[i + 1] = row[i] + (ch == c)
        counts.append(row)
    never = 10**9
    best = -never
    for a in range(5):
        for b in range(5):
            if a == b:
                continue
            ca, cb = counts[a], counts[b]
            # lowest[state] is the least count(a) - count(b) over start positions, at least k back,
            # whose parities of count(a) and count(b) are that state.
            lowest = [never] * 4
            for j in range(k, n + 1):
                i = j - k
                start_state = (ca[i] & 1) * 2 + (cb[i] & 1)
                if ca[i] - cb[i] < lowest[start_state]:
                    lowest[start_state] = ca[i] - cb[i]
                # The piece from i to j has an odd count of a and an even count of b exactly when
                # the start has the opposite parity for a and the same parity for b.
                need = (1 - (ca[j] & 1)) * 2 + (cb[j] & 1)
                if lowest[need] < never:
                    best = max(best, ca[j] - cb[j] - lowest[need])
    return best

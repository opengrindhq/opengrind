def max_difference(s: str, k: int) -> int:
    # Wrong on purpose: only substrings of exactly length k are looked at, never longer ones.
    best = -10**9
    for start in range(len(s) - k + 1):
        counts = [0] * 5
        for ch in s[start:start + k]:
            counts[int(ch)] += 1
        for a in range(5):
            if counts[a] % 2 == 1:
                for b in range(5):
                    if counts[b] % 2 == 0:
                        best = max(best, counts[a] - counts[b])
    return best

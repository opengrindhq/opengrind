def max_difference(s: str, k: int) -> int:
    best = -10**9
    n = len(s)
    for start in range(n):
        counts = [0] * 5
        for end in range(start, n):
            counts[int(s[end])] += 1
            if end - start + 1 < k:
                continue
            # Every odd-count digit against every even-count digit (a zero count is even).
            for a in range(5):
                if counts[a] % 2 == 1:
                    for b in range(5):
                        if counts[b] % 2 == 0:
                            best = max(best, counts[a] - counts[b])
    return best

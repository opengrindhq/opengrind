def count_substrings(s: str, t: str) -> int:
    # Wrong on purpose: every length from the first difference on counts, even with a second difference in it.
    n, m = len(s), len(t)
    total = 0
    for i in range(n):
        for j in range(m):
            differ = 0  # positions that differ so far, walking right from s[i] and t[j]
            pairs = 0  # pairs that start here and differ somewhere
            for k in range(min(n - i, m - j)):
                a, b = i + k, j + k  # the two positions compared now
                if s[a] != t[b]:
                    differ += 1
                if differ >= 1:
                    pairs += 1
            total += pairs
    return total

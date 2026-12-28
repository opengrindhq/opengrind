def count_substrings(s: str, t: str) -> int:
    n, m = len(s), len(t)
    total = 0
    for start in range(n):
        matched = 0
        end = n
        for r in range(start, n):
            if s[r] == t[matched]:
                matched += 1
                if matched == m:
                    end = r
                    break
        good = end - start
        total += good
    return total

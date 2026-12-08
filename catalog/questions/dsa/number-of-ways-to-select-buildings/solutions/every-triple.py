def number_of_ways(s: str) -> int:
    n = len(s)
    ways = 0
    for i in range(n):
        for j in range(i + 1, n):
            # The middle pick must be the other type.
            if s[j] == s[i]:
                continue
            for k in range(j + 1, n):
                if s[k] == s[i]:
                    ways += 1
    return ways

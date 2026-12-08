def number_of_arrays(s: str, k: int) -> int:
    MOD = 10**9 + 7
    n = len(s)
    ways = [0] * (n + 1)
    ways[0] = 1
    for end in range(1, n + 1):
        for start in range(end):
            if s[start] == "0" or end - start > len(str(k)):
                continue
            if int(s[start:end]) <= k:
                ways[end] = (ways[end] + ways[start]) % MOD
    return ways[n]

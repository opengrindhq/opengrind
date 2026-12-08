def number_of_arrays(s: str, k: int) -> int:
    # Wrong on purpose: the length limit is applied, but the value is never compared with k.
    MOD = 10**9 + 7
    n = len(s)
    longest = len(str(k))
    ways = [0] * (n + 1)
    ways[0] = 1
    for end in range(1, n + 1):
        for length in range(1, min(longest, end) + 1):
            start = end - length
            if s[start] == "0":
                continue
            ways[end] = (ways[end] + ways[start]) % MOD
    return ways[n]

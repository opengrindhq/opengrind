def number_of_arrays(s: str, k: int) -> int:
    MOD = 10**9 + 7
    n = len(s)
    # A number with more digits than k is bigger than k, so no piece is longer than this.
    longest = len(str(k))
    ways = [0] * (n + 1)
    ways[0] = 1
    for end in range(1, n + 1):
        for length in range(1, min(longest, end) + 1):
            start = end - length
            if s[start] == "0" or int(s[start:end]) > k:
                continue
            ways[end] = (ways[end] + ways[start]) % MOD
    return ways[n]

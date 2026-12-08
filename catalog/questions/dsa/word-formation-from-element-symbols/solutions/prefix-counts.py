def count_formations(word: str, symbols: list[str]) -> int:
    MOD = 1000000007
    allowed = set(symbols)
    longest = max((len(s) for s in symbols), default=0)
    n = len(word)
    ways = [0] * (n + 1)
    ways[0] = 1
    for end in range(1, n + 1):
        for length in range(1, min(longest, end) + 1):
            if word[end - length:end] in allowed:
                ways[end] = (ways[end] + ways[end - length]) % MOD
    return ways[n]

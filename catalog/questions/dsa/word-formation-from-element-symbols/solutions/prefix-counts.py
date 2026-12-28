def count_formations(word: str, symbols: list[str]) -> int:
    MOD = 1000000007
    allowed = set(symbols)
    longest = max((len(s) for s in symbols), default=0)
    n = len(word)
    # ways[k]: in how many ways the first k letters can be built
    ways = [0] * (n + 1)
    ways[0] = 1  # one way to build nothing
    for end in range(1, n + 1):
        for length in range(1, min(longest, end) + 1):
            start = end - length
            piece = word[start:end]
            if piece in allowed:
                ways[end] = (ways[end] + ways[start]) % MOD
    return ways[n]

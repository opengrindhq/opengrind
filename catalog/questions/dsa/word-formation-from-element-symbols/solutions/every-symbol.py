def count_formations(word: str, symbols: list[str]) -> int:
    MOD = 1000000007
    allowed = set(symbols)
    longest = max((len(s) for s in symbols), default=0)
    n = len(word)

    def count_from(start: int) -> int:
        # In how many ways can the letters from start to the end be built?
        if start == n:
            return 1  # nothing is left: this way is finished
        total = 0
        for length in range(1, min(longest, n - start) + 1):
            piece = word[start:start + length]
            if piece in allowed:
                rest = count_from(start + length)
                total = (total + rest) % MOD
        return total

    return count_from(0)

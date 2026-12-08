def count_formations(word: str, symbols: list[str]) -> int:
    # Wrong on purpose: take the longest symbol that fits, never go back to a shorter one.
    allowed = set(symbols)
    longest = max((len(s) for s in symbols), default=0)
    pos = 0
    while pos < len(word):
        for length in range(min(longest, len(word) - pos), 0, -1):
            if word[pos:pos + length] in allowed:
                pos += length
                break
        else:
            return 0
    return 1

def longest_repeating_subsequence(text: str) -> int:
    # Wrong on purpose: looks for a repeated piece of side-by-side letters, not for letters taken with gaps.
    n = len(text)
    for length in range(n, 0, -1):
        seen = set()
        for start in range(n - length + 1):
            piece = text[start:start + length]
            if piece in seen:
                return length
            seen.add(piece)
    return 0

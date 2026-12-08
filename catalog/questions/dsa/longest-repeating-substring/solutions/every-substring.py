def longest_repeating_substring(s: str) -> int:
    n = len(s)
    for length in range(n - 1, 0, -1):
        seen = set()
        for start in range(n - length + 1):
            piece = s[start:start + length]
            if piece in seen:
                return length
            seen.add(piece)
    return 0

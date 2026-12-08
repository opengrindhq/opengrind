def longest_palindrome(s: str) -> str:
    # Wrong on purpose: only considers pieces that start at the first character.
    best = s[0]
    for end in range(1, len(s) + 1):
        piece = s[:end]
        if len(piece) > len(best) and piece == piece[::-1]:
            best = piece
    return best

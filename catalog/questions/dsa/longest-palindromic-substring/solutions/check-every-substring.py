def is_palindrome(piece: str) -> bool:
    left, right = 0, len(piece) - 1
    while left < right:
        if piece[left] != piece[right]:
            return False
        left += 1
        right -= 1
    return True


def longest_palindrome(s: str) -> str:
    best = s[0]
    n = len(s)
    for start in range(n):
        for end in range(start + 1, n + 1):
            piece = s[start:end]
            if is_palindrome(piece) and len(piece) > len(best):
                best = piece
    return best

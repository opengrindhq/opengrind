def min_moves_to_make_palindrome(s: str) -> int:
    # Wrong on purpose: pairs the first letter with the nearest later copy instead of the last one.
    chars = list(s)
    moves = 0
    while len(chars) > 1:
        c = chars[0]
        if c in chars[1:]:
            j = chars.index(c, 1)
            moves += len(chars) - 1 - j
            chars.pop(j)
            chars.pop(0)
        else:
            moves += len(chars) // 2
            chars.pop(0)
    return moves

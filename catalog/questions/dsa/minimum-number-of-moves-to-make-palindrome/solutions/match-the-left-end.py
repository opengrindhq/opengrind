def min_moves_to_make_palindrome(s: str) -> int:
    chars = list(s)
    moves = 0
    while len(chars) > 1:
        c = chars[0]
        j = len(chars) - 1 - chars[::-1].index(c)
        if j == 0:
            # The only copy of c is at the front, so it has to go to the centre.
            swaps = len(chars) // 2
            chars.pop(0)
        else:
            swaps = len(chars) - 1 - j
            chars.pop(j)
            chars.pop(0)
        moves += swaps
    return moves

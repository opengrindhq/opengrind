def min_operations(s: str) -> int:
    # Wrong on purpose: doubles the moment a doubling fits, and appends only when it doesn't.
    n = len(s)
    length = 0
    moves = 0
    while length < n:
        fits = length > 0 and s[:length] == s[length:2 * length]
        if fits:
            length = 2 * length
        else:
            length = length + 1
        moves += 1
        built = s[:length]
    return moves

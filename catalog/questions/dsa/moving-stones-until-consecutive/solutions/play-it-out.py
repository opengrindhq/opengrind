def num_moves_stones(a, b, c):
    x, y, z = sorted((a, b, c))

    # Most moves: an outer stone steps in by one spot at a time.
    low, high = x, z
    most = 0
    free = high - low - 2
    while free > 0:
        if high - y > 1:
            high -= 1
        else:
            low += 1
        free = high - low - 2
        most += 1

    # Fewest moves: try every first move. If none ends the game, two moves always can.
    least = 0 if z - x == 2 else 2
    moves = [(lifted, lands) for lifted in (x, z) for lands in range(x + 1, z) if lands != y]
    for lifted, lands in moves:
        left = y if lifted == x else x
        right = y if lifted == z else z
        first = min(left, lands)
        last = max(right, lands)
        apart = last - first
        if apart == 2:
            least = 1
    return [least, most]

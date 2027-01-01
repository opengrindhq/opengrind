def minimum_pushes(word: str) -> int:
    total = 0
    for i in range(len(word)):
        # Every eight letters before this one fill a whole row of places.
        full_rows = i // 8
        pushes = full_rows + 1
        total += pushes
    return total

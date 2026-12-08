def max_consecutive(bottom: int, top: int, special: list[int]) -> int:
    special_set = set(special)
    best = run = 0
    for floor in range(bottom, top + 1):
        if floor in special_set:
            run = 0
        else:
            run += 1
            best = max(best, run)
    return best

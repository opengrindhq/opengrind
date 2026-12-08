def can_make_arithmetic_progression(arr):
    ordered = sorted(arr)
    gap = ordered[1] - ordered[0]
    return all(ordered[i + 1] - ordered[i] == gap for i in range(len(ordered) - 1))

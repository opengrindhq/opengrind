def can_make_arithmetic_progression(arr):
    ordered = sorted(arr)
    gap = ordered[1] - ordered[0]
    for i in range(len(ordered) - 1):
        left, right = ordered[i], ordered[i + 1]
        next_gap = right - left
        if next_gap != gap:
            return False
    return True

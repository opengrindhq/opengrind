def can_make_arithmetic_progression(arr):
    # Wrong on purpose: compares the numbers in the order given, as if they could not be rearranged.
    gap = arr[1] - arr[0]
    for i in range(len(arr) - 1):
        left, right = arr[i], arr[i + 1]
        next_gap = right - left
        if next_gap != gap:
            return False
    return True

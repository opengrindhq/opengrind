def can_make_arithmetic_progression(arr):
    # Wrong on purpose: compares the numbers in the order given, as if they could not be rearranged.
    gap = arr[1] - arr[0]
    return all(arr[i + 1] - arr[i] == gap for i in range(len(arr) - 1))

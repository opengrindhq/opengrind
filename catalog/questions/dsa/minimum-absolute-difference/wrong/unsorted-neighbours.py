def minimum_abs_difference(arr: list[int]) -> list[list[int]]:
    # Wrong on purpose: compares neighbours in the order given, without sorting first.
    gaps = [abs(arr[i + 1] - arr[i]) for i in range(len(arr) - 1)]
    best = min(gaps)
    return [sorted([arr[i], arr[i + 1]]) for i in range(len(gaps)) if gaps[i] == best]

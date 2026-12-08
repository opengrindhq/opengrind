def maximum_difference_parity(arr: list[int]) -> str:
    # Wrong on purpose: the gap is measured from the first value only.
    gap = max(abs(v - arr[0]) for v in arr)
    return 'ODD' if gap % 2 else 'EVEN'

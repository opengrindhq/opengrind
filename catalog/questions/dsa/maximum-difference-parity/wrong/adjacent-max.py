def maximum_difference_parity(arr: list[int]) -> str:
    # Wrong on purpose: only neighbouring values are compared.
    gap = max(abs(arr[i + 1] - arr[i]) for i in range(len(arr) - 1)) if len(arr) > 1 else 0
    return 'ODD' if gap % 2 else 'EVEN'

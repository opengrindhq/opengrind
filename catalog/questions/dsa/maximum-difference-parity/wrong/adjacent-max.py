def maximum_difference_parity(arr: list[int]) -> str:
    # Wrong on purpose: only the gaps between neighbours in the list are measured.
    gap = max(abs(arr[i + 1] - arr[i]) for i in range(len(arr) - 1)) if len(arr) > 1 else 0
    return 'ODD' if gap % 2 else 'EVEN'

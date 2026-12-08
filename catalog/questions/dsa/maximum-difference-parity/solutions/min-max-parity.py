def maximum_difference_parity(arr: list[int]) -> str:
    gap = max(arr) - min(arr)
    return 'ODD' if gap % 2 else 'EVEN'

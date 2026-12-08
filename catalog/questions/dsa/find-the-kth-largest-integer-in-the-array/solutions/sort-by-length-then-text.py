def kth_largest_number(nums: list[str], k: int) -> str:
    # A longer digit string is a larger number, and equal lengths compare like text.
    ordered = sorted(nums, key=lambda text: (len(text), text), reverse=True)
    return ordered[k - 1]

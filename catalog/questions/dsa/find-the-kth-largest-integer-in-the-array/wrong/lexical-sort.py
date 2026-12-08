def kth_largest_number(nums: list[str], k: int) -> str:
    # Wrong on purpose: sorts the digit strings as plain text, so "9" ranks above "100".
    return sorted(nums, reverse=True)[k - 1]

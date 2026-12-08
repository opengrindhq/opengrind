def kth_largest_number(nums: list[str], k: int) -> str:
    # Wrong on purpose: orders by length only, so strings of equal length keep their input order.
    return sorted(nums, key=len, reverse=True)[k - 1]

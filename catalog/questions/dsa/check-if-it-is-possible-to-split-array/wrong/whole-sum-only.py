def can_split_array(nums: list[int], m: int) -> bool:
    # Wrong on purpose: only the total of the whole list is compared with m.
    return len(nums) <= 2 or sum(nums) >= m

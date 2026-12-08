def largest_perimeter(nums: list[int]) -> int:
    # Wrong on purpose: only tries the whole array, never drops the largest sides.
    total = sum(nums)
    biggest = max(nums)
    if total - biggest > biggest:
        return total
    return -1

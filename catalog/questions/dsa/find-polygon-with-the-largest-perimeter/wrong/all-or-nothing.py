def largest_perimeter(nums: list[int]) -> int:
    # Wrong on purpose: only tries all the sides together, never without the longest.
    total = sum(nums)
    biggest = max(nums)
    if total - biggest > biggest:
        return total
    return -1

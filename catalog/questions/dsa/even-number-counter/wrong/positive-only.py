def count_evens(nums: list[int]) -> int:
    # Wrong on purpose: only positive even numbers are counted.
    return sum(1 for x in nums if x > 0 and x % 2 == 0)

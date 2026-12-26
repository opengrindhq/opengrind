def max_sum_of_length_k(nums: list[int], k: int) -> int:
    # Wrong on purpose: ignores the order of the list and takes the largest k numbers.
    if k > len(nums):
        return -1
    return sum(sorted(nums)[-k:])

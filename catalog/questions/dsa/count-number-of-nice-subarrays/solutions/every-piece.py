def number_of_subarrays(nums: list[int], k: int) -> int:
    count = 0
    for start in range(len(nums)):
        odd = 0
        for end in range(start, len(nums)):
            odd += nums[end] % 2  # how many odd numbers the piece from start to end holds
            if odd == k:
                count += 1
            elif odd > k:
                break
    return count

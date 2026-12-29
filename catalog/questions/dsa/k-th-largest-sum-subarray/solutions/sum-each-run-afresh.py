def kth_largest_subarray_sum(nums: list[int], k: int) -> int:
    sums = []
    n = len(nums)
    for start in range(n):
        for end in range(start, n):
            # Forget the last sum and add this run from its first element.
            size = end - start + 1
            total = 0
            for offset in range(size):
                total += nums[start + offset]
            sums.append(total)
    sums.sort()
    place = len(sums) - k
    return sums[place]

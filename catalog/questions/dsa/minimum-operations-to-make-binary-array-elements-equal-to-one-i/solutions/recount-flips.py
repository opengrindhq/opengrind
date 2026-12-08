def min_operations(nums: list[int]) -> int:
    n = len(nums)
    starts = []
    for i in range(n):
        covering = sum(1 for s in starts if s <= i <= s + 2)
        if (nums[i] + covering) % 2 == 0:
            if i + 2 >= n:
                return -1
            starts.append(i)
    return len(starts)

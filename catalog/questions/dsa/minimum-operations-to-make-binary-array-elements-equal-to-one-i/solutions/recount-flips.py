def min_operations(nums: list[int]) -> int:
    n = len(nums)
    starts = []
    for i in range(n):
        covering = 0
        for s in starts:
            if s <= i <= s + 2:
                covering += 1
        reads = (nums[i] + covering) % 2
        if reads == 0:
            if i + 2 >= n:
                return -1
            starts.append(i)
    return len(starts)

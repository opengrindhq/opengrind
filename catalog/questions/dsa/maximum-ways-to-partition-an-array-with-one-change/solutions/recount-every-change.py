def ways_to_partition(nums: list[int], k: int) -> int:
    def count(arr: list[int]) -> int:
        total = sum(arr)
        before = 0
        ways = 0
        for p in range(1, len(arr)):
            before += arr[p - 1]
            if 2 * before == total:
                ways += 1
        return ways

    best = count(nums)
    for i in range(len(nums)):
        changed = nums[:]
        changed[i] = k
        best = max(best, count(changed))
    return best

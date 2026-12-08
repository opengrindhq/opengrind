def find_duplicate(nums: list[int]) -> int:
    low, high = 1, len(nums) - 1
    while low < high:
        mid = (low + high) // 2
        # Values 1..mid can hold at most mid distinct numbers, so extra copies here mean the repeat is <= mid.
        at_most_mid = sum(1 for x in nums if x <= mid)
        if at_most_mid > mid:
            high = mid
        else:
            low = mid + 1
    return low

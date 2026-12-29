def most_frequent(nums: list[int], key: int) -> int:
    n = len(nums)
    best, most = -1, 0
    for t in range(n):
        value = nums[t]
        count = 0
        for i in range(n - 1):  # the last number has nothing after it
            if nums[i] == key and nums[i + 1] == value:
                count += 1
        if count > most:
            best, most = value, count
    return best

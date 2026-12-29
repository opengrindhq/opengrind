def most_frequent(nums: list[int], key: int) -> int:
    counts = {}
    for i in range(len(nums) - 1):  # the last number has nothing after it
        number, follower = nums[i], nums[i + 1]
        if number == key:
            times = counts.get(follower, 0) + 1
            counts[follower] = times
    best, most = -1, 0
    for value, count in counts.items():
        if count > most:
            best, most = value, count
    return best

def count_range_sum(nums: list[int], lower: int, upper: int) -> int:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    count = 0
    for i in range(len(prefix)):
        for j in range(i + 1, len(prefix)):
            # The numbers from position i up to, but not including, position j.
            stretch = prefix[j] - prefix[i]
            fits = lower <= stretch <= upper
            if fits:
                count += 1
    return count

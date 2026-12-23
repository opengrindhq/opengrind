def get_subarray_beauty(nums, k, x):
    # tally[v + 50] counts the values equal to v in the current run, for v from -50 to 50.
    tally = [0] * 101
    beauties = []
    for i, entering in enumerate(nums):
        start = max(0, i - k + 1)  # the run is nums[start..i]
        tally[entering + 50] += 1
        if i >= k:
            leaving = nums[start - 1]
            tally[leaving + 50] -= 1
        if i >= k - 1:
            beauty = 0
            total = 0
            for index in range(50):  # the negative values, -50 up to -1
                total += tally[index]
                if total >= x:
                    beauty = index - 50
                    break
            beauties.append(beauty)
    return beauties

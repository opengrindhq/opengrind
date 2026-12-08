def get_subarray_beauty(nums, k, x):
    # tally[v + 50] counts the values equal to v in the current run, for v from -50 to 50.
    tally = [0] * 101
    beauties = []
    for i, value in enumerate(nums):
        tally[value + 50] += 1
        if i >= k:
            tally[nums[i - k] + 50] -= 1
        if i >= k - 1:
            beauty = 0
            running = 0
            for index in range(50):  # the negative values, -50 up to -1
                running += tally[index]
                if running >= x:
                    beauty = index - 50
                    break
            beauties.append(beauty)
    return beauties

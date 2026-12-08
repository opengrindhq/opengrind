def is_possible(nums):
    runs = []  # each open run as [last value, length]
    for x in nums:
        extended = False
        for run in runs:
            if run[0] == x - 1:  # wrong: takes the first run found, not the shortest
                run[0] = x
                run[1] += 1
                extended = True
                break
        if not extended:
            runs.append([x, 1])
    return all(length >= 3 for _, length in runs)

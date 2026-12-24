def is_possible(nums):
    runs = []  # each open run as [last value, length]
    for x in nums:
        need = x - 1
        extended = False
        for pick, run in enumerate(runs):
            if run[0] == need:  # wrong: takes the first run found, not the shortest
                run[0] = x
                run[1] += 1
                extended = True
                break
        if not extended:
            pick = len(runs)
            runs.append([x, 1])
    return all(length >= 3 for _, length in runs)

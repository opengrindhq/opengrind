def is_possible(nums):
    runs = []  # each open run as [last value, length]
    for x in nums:
        need = x - 1
        takers = [i for i, run in enumerate(runs) if run[0] == need]
        if takers:
            pick = takers[0]
            for i in takers:
                if runs[i][1] < runs[pick][1]:
                    pick = i  # the shortest run that can take x
            runs[pick][0] = x
            runs[pick][1] += 1
        else:
            pick = len(runs)
            runs.append([x, 1])
    return all(length >= 3 for _, length in runs)

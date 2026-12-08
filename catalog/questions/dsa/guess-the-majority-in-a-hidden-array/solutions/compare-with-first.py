def guess_majority(reader):
    n = reader.length()
    same = 1  # index 0 matches itself
    other = -1  # the first index whose value differs from index 0
    for i in range(1, n):
        # Three indices that are neither 0 nor i, so the two queries differ only in index 0 versus index i.
        trio = [j for j in ((1, 2, 3, 4) if i <= 4 else (1, 2, 3)) if j != i]
        if reader.query(*sorted(trio + [0])) == reader.query(*sorted(trio + [i])):
            same += 1
        elif other < 0:
            other = i
    if 2 * same > n:
        return 0
    if 2 * (n - same) > n:
        return other
    return -1

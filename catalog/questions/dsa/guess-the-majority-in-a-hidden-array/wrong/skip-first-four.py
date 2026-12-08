def guess_majority(reader):
    # Wrong on purpose: indices 1 to 4 are assumed to match index 0 without being checked.
    n = reader.length()
    same = 5
    other = -1
    for i in range(5, n):
        trio = [1, 2, 3]
        if reader.query(*sorted(trio + [0])) == reader.query(*sorted(trio + [i])):
            same += 1
        elif other < 0:
            other = i
    if 2 * same > n:
        return 0
    if 2 * (n - same) > n:
        return other
    return -1

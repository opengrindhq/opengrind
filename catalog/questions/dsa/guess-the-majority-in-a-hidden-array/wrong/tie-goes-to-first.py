def guess_majority(reader):
    # Wrong on purpose: a tie is treated as a win for index 0 instead of -1.
    n = reader.length()
    same = 1
    other = -1
    for i in range(1, n):
        trio = [j for j in ((1, 2, 3, 4) if i <= 4 else (1, 2, 3)) if j != i]
        if reader.query(*sorted(trio + [0])) == reader.query(*sorted(trio + [i])):
            same += 1
        elif other < 0:
            other = i
    if 2 * same >= n:
        return 0
    return other

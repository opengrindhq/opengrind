def find_latest_step(arr: list[int], m: int) -> int:
    n = len(arr)
    row = [0] * (n + 1)  # row[i] is 1 once cell i is filled; cell 0 is not used
    last = -1
    for step, pos in enumerate(arr, 1):
        row[pos] = 1
        # Read the whole row and measure every group in it.
        sizes = []
        size = 0
        for cell in range(1, n + 1):
            if row[cell] == 1:
                size += 1
            elif size > 0:
                sizes.append(size)
                size = 0
        if size > 0:
            sizes.append(size)  # the group that reaches the end of the row
        if m in sizes:
            last = step
    return last

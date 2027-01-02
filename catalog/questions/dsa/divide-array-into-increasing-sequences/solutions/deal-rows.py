def divide_into_increasing(nums: list[int], k: int) -> str:
    groups = 1
    while groups * k <= len(nums):
        rows = [[] for _ in range(groups)]
        fits = True
        for i, x in enumerate(nums):
            row = i % groups  # deal the numbers to the rows in turn
            if rows[row] and rows[row][-1] >= x:
                fits = False  # this row would stop going up
                break
            rows[row].append(x)
        if fits:
            return "YES"
        groups += 1
    return "NO"

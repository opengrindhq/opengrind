def are_similar(mat: list[list[int]], k: int) -> bool:
    for i, row in enumerate(mat):
        m = len(row)
        s = k % m
        if i % 2 == 1:
            s = (m - s) % m  # a right shift by s is a left shift by m - s
        if any(row[(j + s) % m] != row[j] for j in range(m)):
            return False
    return True

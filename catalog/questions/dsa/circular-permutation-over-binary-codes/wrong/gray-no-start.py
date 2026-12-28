def circular_permutation(n: int, start: int) -> list[int]:
    # Wrong on purpose: the loop that begins at 0, returned as it is. start is never used.
    res = []
    for i in range(1 << n):
        half = i >> 1
        code = i ^ half
        res.append(code)
    return res

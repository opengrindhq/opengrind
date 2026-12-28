def circular_permutation(n: int, start: int) -> list[int]:
    # The codes loop through every number from 0, one bit per step.
    # XOR with start moves the first one to start and keeps every one-bit difference.
    res = []
    for i in range(1 << n):
        half = i >> 1
        code = i ^ half
        value = start ^ code
        res.append(value)
    return res

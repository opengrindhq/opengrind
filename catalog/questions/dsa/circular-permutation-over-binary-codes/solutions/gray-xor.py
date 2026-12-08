def circular_permutation(n: int, start: int) -> list[int]:
    # The reflected Gray code loops through every number, one bit per step.
    # XOR with start moves its first element to start and keeps every one-bit difference.
    return [start ^ (i ^ (i >> 1)) for i in range(1 << n)]

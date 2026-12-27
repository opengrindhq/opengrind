def pairwise_xor_transform(arr: list[int]) -> list[int]:
    # Wrong on purpose: works from the right and overwrites, so every pair but the rightmost reads a neighbour already overwritten.
    a = list(arr)
    for i in range(len(a) - 2, -1, -1):
        j = i + 1
        a[i] = a[i] ^ a[j]
    return a

def pairwise_xor_transform(arr: list[int]) -> list[int]:
    # Wrong on purpose: works from the right and overwrites, so each pair reads a neighbour already changed.
    a = list(arr)
    for i in range(len(a) - 2, -1, -1):
        a[i] = a[i] ^ a[i + 1]
    return a

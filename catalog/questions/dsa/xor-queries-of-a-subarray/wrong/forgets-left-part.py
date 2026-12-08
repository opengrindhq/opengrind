def xor_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the XOR of everything up to the right end, without removing what comes before the left end.
    prefix = [0] * (len(arr) + 1)
    for i, value in enumerate(arr):
        prefix[i + 1] = prefix[i] ^ value
    return [prefix[right + 1] for left, right in queries]

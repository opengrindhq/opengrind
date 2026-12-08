def xor_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    # prefix[i] is the XOR of the values before position i.
    prefix = [0] * (len(arr) + 1)
    for i, value in enumerate(arr):
        prefix[i + 1] = prefix[i] ^ value
    return [prefix[right + 1] ^ prefix[left] for left, right in queries]

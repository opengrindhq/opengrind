def xor_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the prefix trick, carried over from sums. Subtraction undoes addition, not XOR.
    prefix = [0] * (len(arr) + 1)
    for i, value in enumerate(arr):
        prefix[i + 1] = prefix[i] + value
    return [prefix[right + 1] - prefix[left] for left, right in queries]

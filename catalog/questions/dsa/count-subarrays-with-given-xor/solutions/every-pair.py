def count_subarrays_with_xor(arr: list[int], target: int) -> int:
    total = 0
    n = len(arr)
    for start in range(n):
        acc = 0
        for end in range(start, n):
            acc ^= arr[end]  # the XOR of the subarray from start to end
            if acc == target:
                total += 1
    return total

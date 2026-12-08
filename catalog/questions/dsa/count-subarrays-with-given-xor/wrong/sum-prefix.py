def count_subarrays_with_xor(arr: list[int], target: int) -> int:
    # Wrong on purpose: copies the subarray sum method, adding instead of XOR.
    counts = {0: 1}
    running = 0
    total = 0
    for value in arr:
        running += value
        total += counts.get(running - target, 0)
        counts[running] = counts.get(running, 0) + 1
    return total

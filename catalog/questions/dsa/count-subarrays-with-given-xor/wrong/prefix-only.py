def count_subarrays_with_xor(arr: list[int], target: int) -> int:
    # Wrong on purpose: only counts stretches that start at the first element.
    running = 0
    total = 0
    for value in arr:
        running ^= value
        if running == target:
            total += 1
    return total

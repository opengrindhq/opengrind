def count_subarrays_with_xor(arr: list[int], target: int) -> int:
    counts = {0: 1}  # how many times each running XOR came up; the empty start counts once
    running = 0
    total = 0
    for value in arr:
        running ^= value
        need = running ^ target  # the running XOR just before a subarray that ends here and gives target
        found = counts.get(need, 0)
        total += found
        counts[running] = counts.get(running, 0) + 1
    return total

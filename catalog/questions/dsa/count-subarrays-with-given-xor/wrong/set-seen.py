def count_subarrays_with_xor(arr: list[int], target: int) -> int:
    # Wrong on purpose: remembers each running value once, not how many times it appeared.
    seen = {0}
    running = 0
    total = 0
    for value in arr:
        running ^= value
        if running ^ target in seen:
            total += 1
        seen.add(running)
    return total

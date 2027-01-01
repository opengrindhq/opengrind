def beautiful_subarrays(nums: list[int]) -> int:
    seen = {0: 1}  # how many times each running XOR came up; the empty start counts once
    running = 0
    count = 0
    for x in nums:
        running ^= x
        found = seen.get(running, 0)  # each earlier equal value starts a balanced run that ends here
        count += found
        seen[running] = found + 1
    return count

def count_subarrays(nums: list[int], k: int) -> int:
    total = 0
    # Pairs [AND value, how many subarrays ending here give it], nearest start first.
    runs: list[list[int]] = []
    for x in nums:
        joined = [[x, 1]]
        for value, count in runs:
            joined.append([value & x, count])

        merged: list[list[int]] = []
        found = 0
        for value, count in joined:
            if merged and merged[-1][0] == value:
                merged[-1][1] += count
            else:
                merged.append([value, count])
            if value == k:
                found += count
        runs = merged
        total += found
    return total

def count_subarrays(nums: list[int], k: int) -> int:
    total = 0
    # Pairs [AND value, subarrays ending here with that AND], nearest start first.
    runs: list[list[int]] = []
    for x in nums:
        updated = [[x, 1]]
        for value, count in runs:
            joined = value & x
            if updated[-1][0] == joined:
                updated[-1][1] += count
            else:
                updated.append([joined, count])
        runs = updated
        total += sum(count for value, count in runs if value == k)
    return total

def destroy_targets(nums: list[int], space: int) -> int:
    best_seed = nums[0]
    best_count = 0
    for seed in nums:
        count = 0
        for v in nums:
            # The machine only moves up, and only by whole steps.
            if v >= seed and (v - seed) % space == 0:
                count += 1
        if count > best_count or (count == best_count and seed < best_seed):
            best_seed = seed
            best_count = count
    return best_seed

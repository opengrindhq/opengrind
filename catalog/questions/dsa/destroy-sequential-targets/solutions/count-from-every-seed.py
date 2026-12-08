def destroy_targets(nums: list[int], space: int) -> int:
    best_seed = None
    best_count = -1
    for seed in nums:
        # A seed reaches the targets that are at least it and differ from it by whole steps.
        count = sum(1 for v in nums if v >= seed and (v - seed) % space == 0)
        if count > best_count or (count == best_count and seed < best_seed):
            best_seed, best_count = seed, count
    return best_seed

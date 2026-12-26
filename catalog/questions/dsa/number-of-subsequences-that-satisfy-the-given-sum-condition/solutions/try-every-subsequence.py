def num_subseq(nums: list[int], target: int) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    count = 0
    for mask in range(1, 1 << n):
        # Each bit of mask says whether that position is in the group.
        chosen = [nums[i] for i in range(n) if mask >> i & 1]
        smallest = min(chosen)
        largest = max(chosen)
        ends = smallest + largest
        if ends <= target:
            count += 1
    return count % MOD

def unique_xor_triplets(nums: list[int]) -> int:
    n = len(nums)
    seen = set()
    for i in range(n):
        for j in range(i, n):
            pair = nums[i] ^ nums[j]
            found = [pair ^ nums[k] for k in range(j, n)]
            seen.update(found)
    return len(seen)

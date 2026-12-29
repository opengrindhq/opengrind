def count_unique_xor_triplets(nums: list[int]) -> int:
    # Wrong on purpose: only triplets of three different positions, i < j < k.
    results = set()
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                value = nums[i] ^ nums[j] ^ nums[k]
                results.add(value)
    return len(results)

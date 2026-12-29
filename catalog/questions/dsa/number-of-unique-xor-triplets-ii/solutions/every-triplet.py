def count_unique_xor_triplets(nums: list[int]) -> int:
    n = len(nums)
    results = set()
    for i in range(n):
        for j in range(i, n):  # j starts at i, so positions may repeat
            pair = nums[i] ^ nums[j]
            for k in range(j, n):
                value = pair ^ nums[k]
                results.add(value)
    return len(results)

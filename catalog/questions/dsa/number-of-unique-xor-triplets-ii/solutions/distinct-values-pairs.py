def count_unique_xor_triplets(nums: list[int]) -> int:
    values = sorted(set(nums))
    pairs = set()
    for a in values:
        for b in values:
            pairs.add(a ^ b)
    results = set()
    for p in pairs:
        for c in values:
            results.add(p ^ c)
    return len(results)

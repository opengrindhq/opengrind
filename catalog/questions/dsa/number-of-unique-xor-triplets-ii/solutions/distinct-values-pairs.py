def count_unique_xor_triplets(nums: list[int]) -> int:
    values = sorted(set(nums))  # a repeated number adds nothing new
    pairs = set()  # every XOR of two values, 0 included
    for a in values:
        from_a = [a ^ b for b in values]
        pairs.update(from_a)
    results = set()
    for p in pairs:  # one pass for each pair result, not for each pair
        from_p = [p ^ c for c in values]
        results.update(from_p)
    return len(results)

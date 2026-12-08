def count_pairs(deliciousness: list[int]) -> int:
    # Wrong on purpose: returns the exact count, forgetting the modulus once the count grows large.
    powers = [1 << k for k in range(22)]
    seen = {}
    total = 0
    for value in deliciousness:
        for p in powers:
            total += seen.get(p - value, 0)
        seen[value] = seen.get(value, 0) + 1
    return total

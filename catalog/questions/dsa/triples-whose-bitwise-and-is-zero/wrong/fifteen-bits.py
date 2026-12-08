def count_triplets(nums: list[int]) -> int:
    # Wrong on purpose: the bit loop stops one bit early, so bit 15 is never tested.
    bits = 15
    size = 1 << 16
    supersets = [0] * size
    for x in nums:
        supersets[x] += 1
    for bit in range(bits):
        for mask in range(size):
            if not ((mask >> bit) & 1):
                supersets[mask] += supersets[mask | (1 << bit)]
    total = 0
    for mask in range(1 << bits):
        term = supersets[mask] ** 3
        total += -term if bin(mask).count("1") % 2 else term
    return total

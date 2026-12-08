def count_triplets(nums: list[int]) -> int:
    bits = 16
    size = 1 << bits
    # supersets[m] ends up as how many values contain every bit of the mask m.
    supersets = [0] * size
    for x in nums:
        supersets[x] += 1
    for bit in range(bits):
        for mask in range(size):
            if not ((mask >> bit) & 1):
                supersets[mask] += supersets[mask | (1 << bit)]
    total = 0
    for mask in range(size):
        term = supersets[mask] ** 3
        total += -term if bin(mask).count("1") % 2 else term
    return total

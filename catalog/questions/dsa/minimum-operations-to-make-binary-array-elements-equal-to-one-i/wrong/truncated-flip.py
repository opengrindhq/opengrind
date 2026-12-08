def min_operations(nums: list[int]) -> int:
    bits = list(nums)
    count = 0
    for i in range(len(bits)):
        if bits[i] == 0:
            for j in range(i, min(i + 3, len(bits))):
                bits[j] ^= 1
            count += 1
    return count if all(bits) else -1

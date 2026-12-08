def min_operations(nums: list[int]) -> int:
    bits = list(nums)
    count = 0
    for i in range(len(bits) - 2):
        if bits[i] == 0:
            # This window is the only one that can fix entry i, so it is forced.
            for j in range(i, i + 3):
                bits[j] ^= 1
            count += 1
    return count if all(bits) else -1

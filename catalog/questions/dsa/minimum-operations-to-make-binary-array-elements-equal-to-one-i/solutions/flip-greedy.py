def min_operations(nums: list[int]) -> int:
    bits = list(nums)
    last_start = len(bits) - 3
    count = 0
    for i in range(last_start + 1):
        if bits[i] == 0:
            # Every earlier window is decided, so only the one starting at i can fix entry i.
            for j in range(i, i + 3):
                bits[j] ^= 1
            count += 1
    return count if all(bits) else -1

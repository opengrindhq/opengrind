def bit_operations(n: int, i: int) -> list[int]:
    # Wrong on purpose: adding sets bit i only when it was 0, and subtracting clears it only when it was 1.
    place = 1 << i
    return [(n >> i) & 1, n + place, n - place, n ^ place, bin(n).count('1')]

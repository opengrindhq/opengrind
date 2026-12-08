def min_operations(s: str) -> int:
    bits = s.lstrip('0')
    if not bits:
        return 0
    return bits.count('1') + len(bits) - 1

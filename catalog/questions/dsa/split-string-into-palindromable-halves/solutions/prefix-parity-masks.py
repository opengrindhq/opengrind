def can_split(s: str) -> bool:
    total = 0
    for ch in s:
        total ^= 1 << (ord(ch) - ord('a'))
    prefix = 0
    for cut in range(1, len(s)):
        moved = s[cut - 1]
        prefix ^= 1 << (ord(moved) - ord('a'))
        suffix = total ^ prefix
        left_odd = bin(prefix).count('1')
        right_odd = bin(suffix).count('1')
        if left_odd <= 2 and right_odd <= 2:
            return True
    return False

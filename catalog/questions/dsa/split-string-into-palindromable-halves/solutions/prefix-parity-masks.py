def can_split(s: str) -> bool:
    total = 0
    for ch in s:
        total ^= 1 << (ord(ch) - ord('a'))
    prefix = 0
    for cut in range(1, len(s)):
        prefix ^= 1 << (ord(s[cut - 1]) - ord('a'))
        suffix = total ^ prefix
        if bin(prefix).count('1') <= 2 and bin(suffix).count('1') <= 2:
            return True
    return False

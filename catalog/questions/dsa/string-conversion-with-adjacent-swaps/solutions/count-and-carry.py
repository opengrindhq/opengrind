def can_convert(a: str, b: str, k: int) -> bool:
    count_a = [0] * 26
    count_b = [0] * 26
    for ch in a:
        count_a[ord(ch) - ord('a')] += 1
    for ch in b:
        count_b[ord(ch) - ord('a')] += 1
    carry = 0
    for c in range(26):
        avail = count_a[c] + carry
        if avail < count_b[c]:
            return False
        excess = avail - count_b[c]
        if c == 25:
            return excess == 0
        if excess % k != 0:
            return False
        carry = excess
    return True

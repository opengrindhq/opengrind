def can_convert(a: str, b: str, k: int) -> bool:
    # Wrong on purpose: each letter is compared with a's own copies only, so raised copies are ignored.
    count_a = [0] * 26
    count_b = [0] * 26
    for ch in a:
        count_a[ord(ch) - ord('a')] += 1
    for ch in b:
        count_b[ord(ch) - ord('a')] += 1
    for c in range(26):
        if count_a[c] < count_b[c]:
            return False
        excess = count_a[c] - count_b[c]
        if excess % k != 0:
            return False
    return True

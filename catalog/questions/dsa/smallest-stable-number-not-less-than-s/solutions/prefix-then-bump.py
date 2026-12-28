def smallest_stable(digits: str, k: int) -> str:
    n = len(digits)
    prefix = list(digits[:k])
    repeated = ''.join(prefix[i % k] for i in range(n))
    # The first position where the two strings differ decides which is larger.
    at = 0
    while at < n and repeated[at] == digits[at]:
        at += 1
    smaller = at < n and repeated[at] < digits[at]
    if not smaller:
        return repeated
    # Add one to the prefix: each 9 at its end turns into 0 and carries to the left.
    j = k - 1
    while prefix[j] == '9':
        prefix[j] = '0'
        j -= 1
    prefix[j] = str(int(prefix[j]) + 1)
    repeated = ''.join(prefix[i % k] for i in range(n))
    return repeated

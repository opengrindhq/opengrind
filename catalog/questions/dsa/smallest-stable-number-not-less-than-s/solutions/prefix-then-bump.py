def smallest_stable(digits: str, k: int) -> str:
    n = len(digits)
    prefix = digits[:k]
    repeated = (prefix * (n // k + 1))[:n]
    if repeated >= digits:
        return repeated
    j = k - 1
    while prefix[j] == '9':
        j -= 1
    bumped = prefix[:j] + str(int(prefix[j]) + 1) + '0' * (k - 1 - j)
    return (bumped * (n // k + 1))[:n]

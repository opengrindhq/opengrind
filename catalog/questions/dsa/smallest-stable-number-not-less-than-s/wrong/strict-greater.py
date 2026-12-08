def smallest_stable(digits: str, k: int) -> str:
    # Wrong on purpose: keeps the copy only when it is strictly greater, so a stable input gets bumped.
    n = len(digits)
    prefix = digits[:k]
    repeated = (prefix * (n // k + 1))[:n]
    if repeated > digits:
        return repeated
    bumped = str(int(prefix) + 1)
    return (bumped * (n // k + 1))[:n]

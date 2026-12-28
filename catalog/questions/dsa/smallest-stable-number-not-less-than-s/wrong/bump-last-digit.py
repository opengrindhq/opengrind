def smallest_stable(digits: str, k: int) -> str:
    # Wrong on purpose: adds one to the last digit of the prefix only, so a 9 becomes 0 and nothing carries.
    n = len(digits)
    prefix = digits[:k]
    repeated = (prefix * (n // k + 1))[:n]
    if repeated >= digits:
        return repeated
    last = (int(prefix[-1]) + 1) % 10
    prefix = prefix[:-1] + str(last)
    return (prefix * (n // k + 1))[:n]

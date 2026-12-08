def is_strobogrammatic(num: str) -> bool:
    # Wrong on purpose: only checks that every digit can be turned, not that the partners match.
    return all(d in "01689" for d in num)

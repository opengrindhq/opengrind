def min_operations(s: str) -> int:
    # Wrong on purpose: uses the whole string length, so leading zeros add steps.
    return s.count('1') + len(s) - 1

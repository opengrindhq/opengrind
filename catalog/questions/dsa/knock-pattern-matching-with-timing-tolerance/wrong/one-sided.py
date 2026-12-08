def check_knocks(pattern: list[int], knocks: list[int], tolerance: int) -> str:
    # Wrong on purpose: only checks that no gap runs too long.
    if len(knocks) != len(pattern) + 1:
        return 'deny'
    for i, stored in enumerate(pattern):
        if knocks[i + 1] - knocks[i] - stored > tolerance:
            return 'deny'
    return 'unlock'

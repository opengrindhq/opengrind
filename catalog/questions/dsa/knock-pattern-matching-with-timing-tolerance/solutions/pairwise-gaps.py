def check_knocks(pattern: list[int], knocks: list[int], tolerance: int) -> str:
    if len(knocks) != len(pattern) + 1:
        return 'deny'
    for i, stored in enumerate(pattern):
        gap = knocks[i + 1] - knocks[i]
        if abs(gap - stored) > tolerance:
            return 'deny'
    return 'unlock'

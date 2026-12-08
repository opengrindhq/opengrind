def can_convert_within(a: str, b: str, k: int) -> bool:
    mismatches = 0
    for x, y in zip(a, b):
        if x != y:
            mismatches += 1
    return mismatches <= k

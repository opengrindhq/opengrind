def can_convert_within(a: str, b: str, k: int) -> bool:
    mismatches = 0
    for i in range(len(a)):
        if a[i] != b[i]:
            mismatches += 1
    return mismatches <= k

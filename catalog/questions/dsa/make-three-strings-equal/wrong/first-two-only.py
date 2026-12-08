def find_minimum_operations(s1: str, s2: str, s3: str) -> int:
    # Wrong on purpose: the shared start is only measured between the first two strings.
    shared = 0
    limit = min(len(s1), len(s2))
    while shared < limit and s1[shared] == s2[shared]:
        shared += 1
    if shared == 0:
        return -1
    return len(s1) + len(s2) + len(s3) - 3 * shared

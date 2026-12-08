def find_minimum_operations(s1: str, s2: str, s3: str) -> int:
    shared = 0
    limit = min(len(s1), len(s2), len(s3))
    while shared < limit and s1[shared] == s2[shared] == s3[shared]:
        shared += 1
    if shared == 0:
        return -1
    return len(s1) + len(s2) + len(s3) - 3 * shared

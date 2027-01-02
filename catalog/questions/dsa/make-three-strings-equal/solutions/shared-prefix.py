def find_minimum_operations(s1: str, s2: str, s3: str) -> int:
    total = len(s1) + len(s2) + len(s3)
    limit = min(len(s1), len(s2), len(s3))
    shared = 0
    while shared < limit:
        letter1, letter2, letter3 = s1[shared], s2[shared], s3[shared]
        if letter1 != letter2 or letter2 != letter3:
            break
        shared += 1
    if shared == 0:
        return -1
    return total - 3 * shared

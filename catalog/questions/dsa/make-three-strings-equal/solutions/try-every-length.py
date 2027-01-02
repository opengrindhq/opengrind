def find_minimum_operations(s1: str, s2: str, s3: str) -> int:
    total = len(s1) + len(s2) + len(s3)
    limit = min(len(s1), len(s2), len(s3))
    for keep in range(limit, 0, -1):
        start1, start2, start3 = s1[:keep], s2[:keep], s3[:keep]
        moves = total - 3 * keep
        # Longest first: the first length that works deletes the fewest letters.
        if start1 == start2 and start2 == start3:
            return moves
    return -1

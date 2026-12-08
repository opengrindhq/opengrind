def are_similar(mat: list[list[int]], k: int) -> bool:
    # Wrong on purpose: k is never reduced modulo the row length, so a slice past the end looks like no shift.
    for i, row in enumerate(mat):
        if i % 2 == 0:
            shifted = row[k:] + row[:k]
        else:
            shifted = row[-k:] + row[:-k]
        if shifted != row:
            return False
    return True

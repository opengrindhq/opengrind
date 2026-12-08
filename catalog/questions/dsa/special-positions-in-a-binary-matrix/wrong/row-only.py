def num_special(mat: list[list[int]]) -> int:
    # Wrong on purpose: a one counts when its row holds no other one, and the column is never checked.
    return sum(row.count(1) for row in mat if sum(row) == 1)

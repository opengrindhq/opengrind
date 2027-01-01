def semi_ordered_permutation(nums: list[int]) -> int:
    row = list(nums)
    n = len(row)
    moves = 0
    while row[0] != 1 or row[n - 1] != n:
        if row[0] != 1:
            at = 0
            while row[at] != 1:
                at += 1
            to = at - 1
        else:
            at = n - 1
            while row[at] != n:
                at -= 1
            to = at + 1
        # The entry next door goes the other way.
        passed = row[to]
        row[to] = row[at]
        row[at] = passed
        moves += 1
    return moves

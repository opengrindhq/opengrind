def maximal_square(matrix):
    # Wrong on purpose: squares the longest run of ones along any row.
    longest = 0
    for row in matrix:
        run = 0
        for cell in row:
            run = run + 1 if cell == "1" else 0
            longest = max(longest, run)
    return longest * longest

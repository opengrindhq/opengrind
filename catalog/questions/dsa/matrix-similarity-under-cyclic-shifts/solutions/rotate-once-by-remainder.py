def are_similar(mat: list[list[int]], k: int) -> bool:
    for i, row in enumerate(mat):
        cols = len(row)
        left_over = k % cols  # a full turn of cols shifts changes nothing
        shift = left_over
        if i % 2 == 1:
            shift = (cols - left_over) % cols  # right by left_over is left by the rest of the turn
        for j in range(cols):
            source = (j + shift) % cols
            if row[source] != row[j]:
                return False
    return True

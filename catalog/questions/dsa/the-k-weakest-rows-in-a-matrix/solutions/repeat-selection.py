def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    chosen = []
    remaining = list(range(len(mat)))
    for _ in range(k):
        best, fewest = -1, len(mat[0]) + 1
        for i in remaining:
            guards = sum(mat[i])  # every cell of the row, counted again each round
            if guards < fewest:  # on a tie the earlier row stays
                best, fewest = i, guards
        chosen.append(best)
        remaining.remove(best)
    return chosen

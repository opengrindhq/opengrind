def k_weakest_rows(mat: list[list[int]], k: int) -> list[int]:
    chosen = []
    remaining = list(range(len(mat)))
    for _ in range(k):
        best = min(remaining, key=lambda i: (sum(mat[i]), i))
        chosen.append(best)
        remaining.remove(best)
    return chosen

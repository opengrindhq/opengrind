def champagne_tower(poured: int, query_row: int, query_glass: int) -> float:
    glasses = [[0.0] * (r + 1) for r in range(query_row + 1)]
    for cup in range(1, poured + 1):
        glasses[0][0] += 1.0
        # Settle from the top down: every glass over one cup passes its extra on.
        for r in range(query_row):
            for c in range(r + 1):
                extra = glasses[r][c] - 1.0
                if extra > 0:
                    half = extra / 2
                    glasses[r][c] = 1.0
                    glasses[r + 1][c] += half
                    glasses[r + 1][c + 1] += half
    return min(1.0, glasses[query_row][query_glass])

NEG = -(10**18)


def max_size_slices(slices: list[int]) -> int:
    picks = len(slices) // 3

    def best_row(values: list[int]) -> int:
        # best[i][j]: the most from the first i values with j of them taken, no two taken values in a row.
        best = [[NEG] * (picks + 1) for _ in range(len(values) + 1)]
        for i in range(len(values) + 1):
            best[i][0] = 0
        for i in range(1, len(values) + 1):
            for j in range(1, picks + 1):
                skip = best[i - 1][j]
                take = best[max(i - 2, 0)][j - 1] + values[i - 1]
                best[i][j] = max(skip, take)
        return best[len(values)][picks]

    # Picking the first slice rules out the last one, and the other way round, so solve both rows.
    return max(best_row(slices[:-1]), best_row(slices[1:]))

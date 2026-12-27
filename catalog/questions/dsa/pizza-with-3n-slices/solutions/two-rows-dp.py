NEG = -(10**18)


def max_size_slices(slices: list[int]) -> int:
    picks = len(slices) // 3
    length = len(slices) - 1  # each row leaves one slice out
    answer = 0
    # The first and last slices touch, so you never get both. Solve the row that starts at slice 0
    # and leaves out the last slice, then the row that starts at slice 1 and leaves out the first.
    for first in (0, 1):
        # best[i][j]: the most from the row's first i slices with j of them taken, no two of them touching.
        best = [[0] + [NEG] * picks for _ in range(length + 1)]
        for i in range(1, length + 1):
            at = first + i - 1
            size = slices[at]
            for j in range(1, picks + 1):
                skip = best[i - 1][j]
                before = best[max(i - 2, 0)][j - 1]
                take = before + size
                best[i][j] = max(skip, take)
        answer = max(answer, best[length][picks])
    return answer

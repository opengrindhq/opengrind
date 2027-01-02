def are_similar(mat: list[list[int]], k: int) -> bool:
    now = [row[:] for row in mat]
    for rounds in range(1, k + 1):
        for i, row in enumerate(now):
            if i % 2 == 0:
                now[i] = row[1:] + row[:1]  # the first value goes round to the end
            else:
                now[i] = row[-1:] + row[:-1]  # the last value goes round to the front
    return now == mat

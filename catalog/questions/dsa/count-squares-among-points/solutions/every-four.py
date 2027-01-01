def count_squares(xs: list[int], ys: list[int]) -> int:
    n = len(xs)

    def gap(p: int, q: int) -> int:
        return (xs[p] - xs[q]) ** 2 + (ys[p] - ys[q]) ** 2

    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                for l in range(k + 1, n):
                    gaps = sorted([gap(i, j), gap(i, k), gap(i, l), gap(j, k), gap(j, l), gap(k, l)])
                    side, diagonal = gaps[0], gaps[5]
                    if gaps[3] == side and gaps[4] == diagonal and diagonal == 2 * side:
                        count += 1
    return count

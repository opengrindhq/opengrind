MOD = 10**9 + 7


def max_area(h: int, w: int, horizontal_cuts: list[int], vertical_cuts: list[int]) -> int:
    def widest_gap(length: int, cuts: list[int]) -> int:
        points = sorted([0] + cuts + [length])
        best = 0
        for i in range(1, len(points)):
            start = points[i - 1]
            end = points[i]
            gap = end - start
            best = max(best, gap)
        return best

    tallest = widest_gap(h, horizontal_cuts)
    widest = widest_gap(w, vertical_cuts)
    area = tallest * widest
    return area % MOD

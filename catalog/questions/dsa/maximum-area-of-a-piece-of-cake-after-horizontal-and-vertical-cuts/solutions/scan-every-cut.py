MOD = 10**9 + 7


def max_area(h: int, w: int, horizontal_cuts: list[int], vertical_cuts: list[int]) -> int:
    def widest_gap(length: int, cuts: list[int]) -> int:
        points = [0] + cuts + [length]
        best = 0
        for i in range(1, len(points)):
            end = points[i]
            start = max(point for point in points if point < end)
            gap = end - start
            best = max(best, gap)
        return best

    tallest = widest_gap(h, horizontal_cuts)
    widest = widest_gap(w, vertical_cuts)
    area = tallest * widest
    return area % MOD

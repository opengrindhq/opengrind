def num_of_ways(n: int) -> int:
    MOD = 10**9 + 7
    # Every way to paint one row: six rows of two colors, then six rows of three colors.
    rows = ["RYR", "RGR", "YRY", "YGY", "GRG", "GYG", "RYG", "RGY", "YRG", "YGR", "GRY", "GYR"]
    # A painting is a list of places in rows, from the top row down.
    paintings = [[first] for first in range(len(rows))]
    for row in range(2, n + 1):
        longer = []
        for painting in paintings:
            above = rows[painting[-1]]
            for place, below in enumerate(rows):
                if above[0] != below[0] and above[1] != below[1] and above[2] != below[2]:
                    longer.append(painting + [place])
        paintings = longer
    total = len(paintings) % MOD
    return total

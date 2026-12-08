def count_pyramids(grid: list[list[int]]) -> int:
    def count_apexes(rows):
        # rows run from the base outward. A fertile cell is one more than the shortest of the three cells
        # below it; `below` and `height` are padded with a zero at each end so edge cells see barren ground.
        width = len(rows[0])
        below = [0] * (width + 2)
        total = 0
        for row in rows:
            height = [0] * (width + 2)
            for c in range(width):
                if row[c]:
                    height[c + 1] = 1 + min(below[c], below[c + 1], below[c + 2])
                    total += height[c + 1] - 1
            below = height
        return total

    # A pyramid has its apex on top, so its base is the bottom row. An inverse pyramid is the reverse.
    return count_apexes(grid[::-1]) + count_apexes(grid)

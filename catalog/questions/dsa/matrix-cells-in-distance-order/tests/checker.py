"""Many orders are right: cells at the same distance may come in any order. Each answer must list every cell of
the grid exactly once, as a [row, col] pair inside the grid, with the distances never going down."""


def check(args, expected, actual):
    rows, cols = args["rows"], args["cols"]
    r_center, c_center = args["r_center"], args["c_center"]
    if type(actual) is not list or len(actual) != rows * cols:
        return False
    seen = set()
    last = 0
    for cell in actual:
        if type(cell) is not list or len(cell) != 2:
            return False
        r, c = cell
        if not (0 <= r < rows and 0 <= c < cols) or (r, c) in seen:
            return False
        seen.add((r, c))
        distance = abs(r - r_center) + abs(c - c_center)
        if distance < last:
            return False
        last = distance
    return True

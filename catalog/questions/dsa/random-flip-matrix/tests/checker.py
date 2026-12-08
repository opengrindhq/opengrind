"""flip is random, so its answers are not compared to expected. Each flip must return a cell that is still 0, reset
must clear the grid, and the constructor returns nothing. When 300 or more cycles of flip-then-reset run on a grid
of at most 4 cells, the first flip must land on every cell about equally often: a chi-square statistic above 25
(at most three degrees of freedom) is rejected. A fair flip stays under 25 in all but about one run in a
hundred thousand; a flip that always takes the first free cell scores in the hundreds."""


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    if len(actual) != len(calls) or actual[0] is not None:
        return False
    m, n = inputs[0][0], inputs[0][1]
    cells = m * n
    taken = set()
    first_pending = True
    epochs = 0
    first_counts = {}
    for i in range(1, len(calls)):
        name = calls[i]
        if name == "reset":
            if actual[i] is not None:
                return False
            taken.clear()
            first_pending = True
        elif name == "flip":
            out = actual[i]
            if type(out) is not list or len(out) != 2 or any(type(x) is not int for x in out):
                return False
            r, c = out
            if not (0 <= r < m and 0 <= c < n) or (r, c) in taken:
                return False
            taken.add((r, c))
            if first_pending:
                first_pending = False
                epochs += 1
                key = r * n + c
                first_counts[key] = first_counts.get(key, 0) + 1
        else:
            return False
    if cells <= 4 and epochs >= 300:
        want = epochs / cells
        chi = sum((first_counts.get(k, 0) - want) ** 2 / want for k in range(cells))
        if chi > 25:
            return False
    return True

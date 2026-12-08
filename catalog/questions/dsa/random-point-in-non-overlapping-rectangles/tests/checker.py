"""Every pick must be an integer point covered by one of the rectangles, edges included. Equal chances can't be
seen in one call, so a long run (1,000 or more picks) is also checked: each rectangle must come up about its
share of the covered points. A picker that favours small rectangles, or that leaves out the top and right
edges, fails this."""


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    rects = inputs[0][0]
    if not isinstance(actual, list) or len(actual) != len(calls):
        return False
    areas = [(x - a + 1) * (y - b + 1) for a, b, x, y in rects]
    total = sum(areas)
    counts = [0] * len(rects)
    picks = 0
    for name, got in zip(calls, actual):
        if name == "Solution":
            continue
        if not isinstance(got, list) or len(got) != 2:
            return False
        u, v = got
        if any(isinstance(t, bool) or not isinstance(t, int) for t in (u, v)):
            return False
        hit = None
        for i, (a, b, x, y) in enumerate(rects):
            if a <= u <= x and b <= v <= y:
                hit = i
                break
        if hit is None:
            return False
        counts[hit] += 1
        picks += 1
    if picks >= 1000:
        for i, area in enumerate(areas):
            if abs(counts[i] / picks - area / total) > 0.05:
                return False
    return True

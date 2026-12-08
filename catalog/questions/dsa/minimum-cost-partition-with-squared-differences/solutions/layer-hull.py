def _useless(m1: int, c1: int, m2: int, c2: int, m3: int, c3: int) -> bool:
    # The middle line is never the minimum when the outer two lines cross before the middle one does.
    return (c3 - c1) * (m1 - m2) <= (c2 - c1) * (m1 - m3)


def min_partition_cost(positions: list[int], fees: list[int], k: int) -> int:
    n = len(positions)
    INF = 1 << 62
    prev = [INF] * (n + 1)  # prev[i]: cheapest split of the first i indexes into the groups so far
    prev[0] = 0
    best = INF
    for _ in range(min(k, n)):
        cur = [INF] * (n + 1)
        # Lines have strictly decreasing slopes. Lines before `head` are never the minimum again.
        slopes: list[int] = []
        icepts: list[int] = []
        head = 0
        for i in range(1, n + 1):
            s = i - 1
            if prev[s] < INF:
                slope = -2 * positions[s]
                icept = prev[s] + fees[s] + positions[s] * positions[s]
                keep = True
                if len(slopes) > head and slopes[-1] == slope:
                    if icepts[-1] <= icept:
                        keep = False
                    else:
                        slopes.pop()
                        icepts.pop()
                if keep:
                    while len(slopes) - head >= 2 and _useless(
                        slopes[-2], icepts[-2], slopes[-1], icepts[-1], slope, icept
                    ):
                        slopes.pop()
                        icepts.pop()
                    slopes.append(slope)
                    icepts.append(icept)
            if len(slopes) > head:
                x = positions[i - 1]
                while len(slopes) - head >= 2 and (
                    slopes[head + 1] * x + icepts[head + 1] <= slopes[head] * x + icepts[head]
                ):
                    head += 1
                cur[i] = slopes[head] * x + icepts[head] + x * x
        prev = cur
        best = min(best, prev[n])
    return best

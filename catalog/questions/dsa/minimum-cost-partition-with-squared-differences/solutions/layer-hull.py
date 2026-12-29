def min_partition_cost(positions: list[int], fees: list[int], k: int) -> int:
    n = len(positions)
    INF = float("inf")
    prev = [INF] * (n + 1)  # prev[i]: cheapest split of the first i indexes into the groups so far
    prev[0] = 0
    best = INF
    # A last group from s to a position x costs slopes[s] * x + icepts[s], plus x * x.
    slopes = [-2 * p for p in positions]
    icepts = [0] * n

    def useless(a: int, b: int, c: int) -> bool:
        # Line b is never the lowest when line c passes under line a no later than b does.
        return (icepts[c] - icepts[a]) * (slopes[a] - slopes[b]) <= (icepts[b] - icepts[a]) * (slopes[a] - slopes[c])

    for g in range(min(k, n)):
        cur = [INF] * (n + 1)
        starts: list[int] = []  # starts still worth keeping, in the order they take the lead
        head = 0  # starts before head have been passed for good
        for i in range(1, n + 1):
            s = i - 1
            if prev[s] < INF:
                icepts[s] = prev[s] + fees[s] + positions[s] * positions[s]
                keep = True
                if len(starts) > head and slopes[starts[-1]] == slopes[s]:
                    # Equal positions give parallel lines: only the lower one matters.
                    if icepts[starts[-1]] <= icepts[s]:
                        keep = False
                    else:
                        starts.pop()
                if keep:
                    while len(starts) - head >= 2 and useless(starts[-2], starts[-1], s):
                        starts.pop()
                    starts.append(s)
            if len(starts) > head:
                x = positions[i - 1]
                while len(starts) - head >= 2 and (
                    slopes[starts[head + 1]] * x + icepts[starts[head + 1]]
                    <= slopes[starts[head]] * x + icepts[starts[head]]
                ):
                    head += 1
                start = starts[head]
                cur[i] = slopes[start] * x + icepts[start] + x * x
        prev = cur
        best = min(best, prev[n])
    return best

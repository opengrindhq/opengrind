def minimum_cost(nums: list[int], cost: list[int], k: int) -> int:
    n = len(nums)
    # prefix[b]: nums[0] + ... + nums[b - 1]. total[b]: cost[0] + ... + cost[b - 1].
    prefix = [0] * (n + 1)
    total = [0] * (n + 1)
    for j in range(n):
        prefix[j + 1] = prefix[j] + nums[j]
        total[j + 1] = total[j] + cost[j]
    # best[b]: the cheapest split of the first b numbers into exactly `pieces` pieces (None if impossible).
    best = [0] + [None] * n
    answer = None
    for pieces in range(1, n + 1):
        # A piece from a to b costs x * (total[b] - total[a]) with x = prefix[b] + k * pieces, so for a fixed
        # number of pieces each earlier cut a is a line: slope -total[a], height best[a], read at x.
        # Slopes only fall as a grows and x only rises as b grows, so a deque with a moving front is enough.
        lines = []
        head = 0
        new = [None] * (n + 1)
        for b in range(pieces, n + 1):
            a = b - 1
            if best[a] is not None:
                m, q = -total[a], best[a]
                while len(lines) - head >= 2:
                    m1, q1 = lines[-2]
                    m2, q2 = lines[-1]
                    if (q - q2) * (m1 - m2) <= (q2 - q1) * (m2 - m):
                        lines.pop()
                    else:
                        break
                lines.append((m, q))
            x = prefix[b] + k * pieces
            while len(lines) - head >= 2 and lines[head][0] * x + lines[head][1] >= lines[head + 1][0] * x + lines[head + 1][1]:
                head += 1
            m, q = lines[head]
            new[b] = m * x + q + x * total[b]
        best = new
        if best[n] is not None and (answer is None or best[n] < answer):
            answer = best[n]
    return answer

from bisect import bisect_right


def min_operations(queries: list[list[int]]) -> int:
    # starts[d - 1] is the smallest number that needs d divisions.
    starts = [4 ** k for k in range(20)]
    # before[d] is the total for all the numbers that need fewer than d divisions.
    before = [0, 0]
    for d in range(1, 20):
        before.append(before[d] + d * (starts[d] - starts[d - 1]))

    def total_up_to(x: int) -> int:
        if x == 0:
            return 0
        d = bisect_right(starts, x)  # x needs d divisions
        below = starts[d - 1] - 1  # the last number that needs fewer
        whole = before[d]
        count = x - below
        part = count * d
        total = whole + part
        return total

    answer = 0
    for low, high in queries:
        up_to_high = total_up_to(high)
        before_low = total_up_to(low - 1)
        divisions = up_to_high - before_low
        operations = (divisions + 1) // 2
        answer += operations
    return answer

from bisect import bisect_right


def min_operations(queries: list[list[int]]) -> int:
    # starts[d - 1] is the smallest number with d base-4 digits.
    starts = [4 ** k for k in range(20)]
    # before[d] is the digit total of every number below starts[d - 1].
    before = [0, 0]
    for d in range(1, 20):
        before.append(before[d] + d * (starts[d] - starts[d - 1]))

    def digit_total(x: int) -> int:
        if x == 0:
            return 0
        d = bisect_right(starts, x)
        return before[d] + d * (x - starts[d - 1] + 1)

    answer = 0
    for low, high in queries:
        digits = digit_total(high) - digit_total(low - 1)
        answer += (digits + 1) // 2
    return answer

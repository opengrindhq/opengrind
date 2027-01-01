def run_sum(first: int, last: int) -> int:
    # The sum of first, first + 1, ..., last. An empty run, where last is first - 1, gives 0.
    count = last - first + 1
    return (first + last) * count // 2


def minimum_sum(n: int, k: int) -> int:
    half = k // 2
    # Two different numbers up to half add up to less than k, so none of them clash.
    small = min(n, half)
    small_sum = run_sum(1, small)
    total = small_sum
    rest = n - small
    # The rest are k, k + 1, and so on. Any pair that includes one of them adds up to more than k.
    last = k + rest - 1
    rest_sum = run_sum(k, last)
    total += rest_sum
    return total

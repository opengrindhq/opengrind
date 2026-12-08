from math import isqrt


def repair_cars(ranks: list[int], cars: int) -> int:
    # Only 100 ranks exist, so group the mechanics by rank: a check then costs about 100 steps.
    count = [0] * 101
    for rank in ranks:
        count[rank] += 1
    distinct = [(rank, c) for rank, c in enumerate(count) if c]

    def cars_done_by(minutes: int) -> int:
        # A rank-r mechanic finishes n cars in r * n * n minutes, so n is at most isqrt(minutes // r).
        return sum(c * isqrt(minutes // rank) for rank, c in distinct)

    low, high = 0, min(ranks) * cars * cars  # the fastest mechanic doing every car alone always works
    while low < high:
        mid = (low + high) // 2
        if cars_done_by(mid) >= cars:
            high = mid
        else:
            low = mid + 1
    return low

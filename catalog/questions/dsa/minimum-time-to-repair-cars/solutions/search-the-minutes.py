from math import isqrt


def repair_cars(ranks: list[int], cars: int) -> int:
    # Only 100 ranks exist, so group the mechanics by rank: a check then costs at most 100 steps.
    count = [0] * 101
    for rank in ranks:
        count[rank] += 1
    distinct = [(rank, c) for rank, c in enumerate(count) if c]

    low, high = 0, min(ranks) * cars * cars  # the fastest mechanic doing every car alone always works
    while low < high:
        mid = (low + high) // 2
        # A rank-r mechanic finishes n cars in r * n * n minutes, so n is at most isqrt(mid // r).
        done = sum(c * isqrt(mid // rank) for rank, c in distinct)
        if done >= cars:
            high = mid  # mid is enough, so every later minute is too; mid may still be the least
        else:
            low = mid + 1  # mid is too early, so every earlier minute is too
    return low

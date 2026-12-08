"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100000
G = 720720  # 2^4 * 3^2 * 5 * 7 * 11 * 13: many small divisors, and G * 1387 stays under 10^9
DIVISORS = [d for d in range(1, G + 1) if G % d == 0 and d <= 2000]


def random_divisors(rng):
    nums = [rng.int(1, 10**9) for _ in range(N)]
    for _ in range(40):
        nums[rng.int(0, N - 1)] = DIVISORS[rng.int(0, len(DIVISORS) - 1)]
    nums_divide = [G * rng.int(1, 1387) for _ in range(N)]
    return {"nums": nums, "nums_divide": nums_divide}


def all_large(rng):
    nums = [999999999] * (N - 1) + [10**9]
    return {"nums": nums, "nums_divide": [10**9] * N}


def prime_divisor(rng):
    # 999999937 is prime, so only 1 or 999999937 itself could divide it; nums never holds either.
    nums = [rng.int(2, 999999936) for _ in range(N)]
    return {"nums": nums, "nums_divide": [999999937] * N}

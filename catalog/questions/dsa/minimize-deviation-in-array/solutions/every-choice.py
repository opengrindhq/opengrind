from itertools import product


def minimum_deviation(nums):
    # Each element can only reach a few values, and elements do not affect each other.
    choices = [reachable(x) for x in nums]
    best = None
    for combo in product(*choices):
        gap = max(combo) - min(combo)
        if best is None or gap < best:
            best = gap
    return best


def reachable(x):
    # Strip the factors of two. The odd part can be doubled once, and halved back to any power of two below x.
    odd, twos = x, 0
    while odd % 2 == 0:
        odd //= 2
        twos += 1
    return [odd << j for j in range(max(twos, 1) + 1)]

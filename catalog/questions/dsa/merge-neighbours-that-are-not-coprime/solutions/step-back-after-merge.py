from math import gcd


def merge_neighbours(nums: list[int]) -> list[int]:
    items = list(nums)
    i = 0
    while i < len(items) - 1:
        left, right = items[i], items[i + 1]
        shared = gcd(left, right)
        if shared > 1:
            merged = left // shared * right
            items[i:i + 2] = [merged]
            i = max(0, i - 1)
        else:
            i += 1
    return items

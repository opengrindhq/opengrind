from math import gcd


def merge_neighbours(nums: list[int]) -> list[int]:
    items = list(nums)
    i = 0
    while i < len(items) - 1:
        g = gcd(items[i], items[i + 1])
        if g > 1:
            items[i:i + 2] = [items[i] // g * items[i + 1]]
            i = max(0, i - 1)
        else:
            i += 1
    return items

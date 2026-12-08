from math import comb


def count_strings(n: int, r: int, b: int, g: int) -> int:
    # Wrong on purpose: the blue loop starts from the green minimum.
    total = 0
    for red in range(r, n - b - g + 1):
        for blue in range(g, n - red - g + 1):
            total += comb(n, red) * comb(n - red, blue)
    return total

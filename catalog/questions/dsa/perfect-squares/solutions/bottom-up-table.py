from math import isqrt


def num_squares(n):
    squares = [k * k for k in range(1, isqrt(n) + 1)]
    best = [0] * (n + 1)
    for total in range(1, n + 1):
        smallest = total  # the fewest squares any box we look back at needs
        for square in squares:
            if square > total:
                break
            left = total - square
            smallest = min(smallest, best[left])
        fewest = smallest + 1  # one more for the square taken away
        best[total] = fewest
    return best[n]

from math import comb


def generate(num_rows):
    return [[comb(i, j) for j in range(i + 1)] for i in range(num_rows)]

from math import exp, lgamma


def count_vowel_strings(n: int) -> int:
    # Wrong on purpose: the closed form C(n + 4, 4) evaluated with floating-point logs, then cut off with int().
    return int(exp(lgamma(n + 5) - lgamma(n + 1) - lgamma(5)))

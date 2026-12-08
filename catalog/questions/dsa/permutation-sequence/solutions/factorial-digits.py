import math


def get_permutation(n: int, k: int) -> str:
    digits = list(range(1, n + 1))
    k -= 1  # zero-based position
    out = []
    for size in range(n, 0, -1):
        block = math.factorial(size - 1)  # arrangements behind each choice of digit
        index, k = divmod(k, block)
        out.append(str(digits.pop(index)))
    return "".join(out)

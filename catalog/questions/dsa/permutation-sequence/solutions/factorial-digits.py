import math


def get_permutation(n: int, k: int) -> str:
    digits = list(range(1, n + 1))  # digits not used yet, in order
    skip = k - 1  # arrangements that come before the answer
    out = []
    for size in range(n, 0, -1):
        block = math.factorial(size - 1)  # arrangements behind each choice of digit
        index, skip = divmod(skip, block)  # whole blocks to pass, and what is left to skip
        digit = digits.pop(index)
        out.append(str(digit))
    return "".join(out)

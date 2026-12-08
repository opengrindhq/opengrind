def get_smallest_string(n: int, k: int) -> str:
    # Wrong on purpose: hands the spare points to the first letters instead of the last.
    letters = [1] * n
    spare = k - n
    for i in range(n):
        add = min(25, spare)
        letters[i] += add
        spare -= add
    return "".join(chr(ord("a") + value - 1) for value in letters)

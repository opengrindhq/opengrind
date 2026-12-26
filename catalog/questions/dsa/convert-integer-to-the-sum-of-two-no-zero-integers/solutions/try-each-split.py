def zero_free(digits: str) -> bool:
    return "0" not in digits


def get_no_zero_integers(n: int) -> list[int]:
    for a in range(1, n):
        b = n - a
        a_digits = str(a)
        b_digits = str(b)
        if zero_free(a_digits) and zero_free(b_digits):
            return [a, b]
    # Never reached: every n from 2 up has a zero-free split.
    return [0, 0]

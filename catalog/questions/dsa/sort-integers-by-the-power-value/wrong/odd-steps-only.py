def get_kth(lo, hi, k):
    # Wrong on purpose: counts only the odd-number steps (3x + 1), not the halvings.
    def power(x):
        steps = 0
        while x != 1:
            if x % 2 == 0:
                x //= 2
            else:
                x = 3 * x + 1
                steps += 1
        return steps

    values = sorted(range(lo, hi + 1), key=lambda x: (power(x), x))
    return values[k - 1]

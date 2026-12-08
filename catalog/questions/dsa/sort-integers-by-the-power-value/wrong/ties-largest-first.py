def get_kth(lo, hi, k):
    # Wrong on purpose: within one power, the larger value is placed first.
    def power(x):
        steps = 0
        while x != 1:
            x = x // 2 if x % 2 == 0 else 3 * x + 1
            steps += 1
        return steps

    values = sorted(range(lo, hi + 1), key=lambda x: (power(x), -x))
    return values[k - 1]

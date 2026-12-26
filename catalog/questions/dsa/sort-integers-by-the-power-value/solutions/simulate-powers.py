def get_kth(lo, hi, k):
    def power(x):
        steps = 0
        while x != 1:
            x = x // 2 if x % 2 == 0 else 3 * x + 1
            steps += 1
        return steps

    items = []  # (power, number)
    for x in range(lo, hi + 1):
        steps = power(x)
        items.append((steps, x))
    items.sort()  # by power, then by number
    return items[k - 1][1]

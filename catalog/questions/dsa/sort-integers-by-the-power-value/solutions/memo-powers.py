def get_kth(lo, hi, k):
    memo = {1: 0}  # the power of each number seen so far

    def power(x):
        # Walk forward until a number with a known power, then fill the path back in.
        path = []
        while x not in memo:
            path.append(x)
            x = x // 2 if x % 2 == 0 else 3 * x + 1
        steps = memo[x]
        for y in reversed(path):
            steps += 1
            memo[y] = steps
        return steps

    items = []  # (power, number)
    for x in range(lo, hi + 1):
        steps = power(x)
        items.append((steps, x))
    items.sort()  # by power, then by number
    return items[k - 1][1]

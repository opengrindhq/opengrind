def find_min_fibonacci_numbers(k: int) -> int:
    fibs = [1, 2]
    while fibs[-1] <= k:
        fibs.append(fibs[-1] + fibs[-2])
    # fewest[amount] is the answer for that amount. Nothing is needed to make 0.
    fewest = [0]
    for amount in range(1, k + 1):
        # 1 always fits, so there is always an earlier amount to build on.
        smallest = fewest[amount - 1]
        for last in fibs:
            if last > amount:
                break
            smallest = min(smallest, fewest[amount - last])
        here = smallest + 1
        fewest.append(here)
    return fewest[k]

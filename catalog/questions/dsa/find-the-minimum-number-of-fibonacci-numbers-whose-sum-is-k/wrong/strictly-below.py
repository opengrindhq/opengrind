def find_min_fibonacci_numbers(k: int) -> int:
    # Wrong on purpose: each step takes the largest Fibonacci number strictly below what is left.
    fibs = [1, 2]
    while fibs[-1] < k:
        fibs.append(fibs[-1] + fibs[-2])
    count = 0
    while k > 0:
        k -= max((f for f in fibs if f < k), default=1)
        count += 1
    return count

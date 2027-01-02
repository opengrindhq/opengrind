def find_min_fibonacci_numbers(k: int) -> int:
    fibs = [1, 2]
    while fibs[-1] <= k:
        fibs.append(fibs[-1] + fibs[-2])
    count = 0
    i = len(fibs) - 1
    rest = k
    while rest > 0:
        # The list is in order, so the index only ever moves down while the leftover shrinks.
        while fibs[i] > rest:
            i -= 1
        taken = fibs[i]
        rest -= taken
        count += 1
    return count

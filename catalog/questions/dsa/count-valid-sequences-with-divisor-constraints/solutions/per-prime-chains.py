def count_nice_sequences(arr: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(arr)
    is_prime = [True] * (n + 1)
    primes = []
    for i in range(2, n + 1):
        if is_prime[i]:
            primes.append(i)
            for j in range(i * i, n + 1, i):
                is_prime[j] = False

    # known[position] is the value a power of a prime must hold, or -1 while it is free.
    known = [-1] * (n + 1)
    for m in range(1, n + 1):
        entry = arr[m - 1]
        if entry == -1:
            continue
        if entry < 0 or entry >= m:
            return 0
        for factor in primes:
            if factor > m:
                break
            power = factor
            while m % power == 0:
                position = power
                before = known[position]
                needed = entry % position
                if before != -1 and before != needed:
                    return 0
                known[position] = needed
                power *= factor

    result = 1
    for p in primes:
        ways = [1]
        previous = 1
        power = p
        while power <= n:
            position = power
            row = [0] * position
            for value in range(position):
                if known[position] == -1 or known[position] == value:
                    row[value] = ways[value % previous]
            ways = row
            previous = position
            power *= p
        choices = sum(ways)
        result = result * choices % MOD
    return result

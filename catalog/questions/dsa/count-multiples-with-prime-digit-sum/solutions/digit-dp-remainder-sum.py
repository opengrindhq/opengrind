def count_prime_digit_multiples(a: int, b: int, k: int) -> int:
    prime = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}
    memo = {}

    # How many ways the last `left` digits can finish a start that has remainder rem and digit sum s.
    def ways(left, rem, s):
        if left == 0:
            return 1 if rem == 0 and s in prime else 0
        key = (left * k + rem) * 91 + s  # one number for all three
        if key in memo:
            return memo[key]
        count = sum(ways(left - 1, (rem * 10 + d) % k, s + d) for d in range(10))
        memo[key] = count
        return count

    # Count N from 0 to x. Zero never counts, since its digit sum is 0.
    def upto(x):
        if x <= 0:
            return 0
        digits = [int(c) for c in str(x)]
        n = len(digits)
        total = rem = s = 0
        for i, c in enumerate(digits):
            # A digit below the bound's digit leaves every later digit free.
            for d in range(c):
                new_rem = (rem * 10 + d) % k
                new_sum = s + d
                found = ways(n - i - 1, new_rem, new_sum)
                total += found
            # Then keep the bound's own digit and move on.
            rem = (rem * 10 + c) % k
            s += c
        itself = 1 if rem == 0 and s in prime else 0
        return total + itself

    up_to_b = upto(b)
    below_a = upto(a - 1)
    return up_to_b - below_a

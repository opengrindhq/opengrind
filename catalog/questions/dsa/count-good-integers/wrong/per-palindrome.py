from math import factorial


def count_good_integers(n, k):
    # Wrong on purpose: counts the arrangements once per palindrome, so shared digit sets are counted again.
    half = (n + 1) // 2
    total = 0
    for first in range(10 ** (half - 1), 10 ** half):
        s = str(first)
        palindrome = s + (s[:-1][::-1] if n % 2 else s[::-1])
        if int(palindrome) % k == 0:
            counts = [0] * 10
            for ch in palindrome:
                counts[int(ch)] += 1
            ways = factorial(n)
            for c in counts:
                ways //= factorial(c)
            if counts[0]:
                shorter = list(counts)
                shorter[0] -= 1
                other = factorial(n - 1)
                for c in shorter:
                    other //= factorial(c)
                ways -= other
            total += ways
    return total

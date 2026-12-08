from math import factorial


def count_good_integers(n, k):
    # Wrong on purpose: counts the arrangements that start with 0 as well.
    half = (n + 1) // 2
    patterns = set()
    for first in range(10 ** (half - 1), 10 ** half):
        s = str(first)
        palindrome = s + (s[:-1][::-1] if n % 2 else s[::-1])
        if int(palindrome) % k == 0:
            counts = [0] * 10
            for ch in palindrome:
                counts[int(ch)] += 1
            patterns.add(tuple(counts))
    total = 0
    for counts in patterns:
        arrangements = factorial(n)
        for c in counts:
            arrangements //= factorial(c)
        total += arrangements
    return total

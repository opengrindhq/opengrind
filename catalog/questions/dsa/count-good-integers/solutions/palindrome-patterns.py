from math import factorial


def arrangements(counts):
    # Distinct orders of a multiset of digits, given how many of each digit there are.
    result = factorial(sum(counts))
    for c in counts:
        result //= factorial(c)
    return result


def count_good_integers(n, k):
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
        total += arrangements(counts)
        if counts[0]:
            # Arrangements that start with 0 are not n-digit integers.
            shorter = list(counts)
            shorter[0] -= 1
            total -= arrangements(shorter)
    return total

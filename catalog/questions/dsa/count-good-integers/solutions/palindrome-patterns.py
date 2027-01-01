from math import factorial


def k_palindromes(n, k):
    # Every n-digit palindrome divisible by k. The first half decides the rest.
    half = (n + 1) // 2
    firsts = [str(first) for first in range(10 ** (half - 1), 10 ** half)]
    palindromes = [s + s[:n // 2][::-1] for s in firsts]
    return [p for p in palindromes if int(p) % k == 0]


def arrangements(digits):
    # How many different orders these digits have. Equal digits can trade places unseen.
    result = factorial(len(digits))
    for d in set(digits):
        result //= factorial(digits.count(d))
    return result


def count_good_integers(n, k):
    palindromes = k_palindromes(n, k)
    numbers = {}
    total = 0
    for palindrome in palindromes:
        digits = "".join(sorted(palindrome))
        if digits in numbers:
            continue
        orders = arrangements(digits)
        # Sorted digits start with their smallest. With a 0 fixed in front, the rest can take any order.
        zero_first = arrangements(digits[1:]) if digits[0] == "0" else 0
        numbers[digits] = orders - zero_first
        total += numbers[digits]
    return total

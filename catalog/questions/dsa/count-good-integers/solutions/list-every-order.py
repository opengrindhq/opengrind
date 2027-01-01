def k_palindromes(n, k):
    # Every n-digit palindrome divisible by k. The first half decides the rest.
    half = (n + 1) // 2
    firsts = [str(first) for first in range(10 ** (half - 1), 10 ** half)]
    palindromes = [s + s[:n // 2][::-1] for s in firsts]
    return [p for p in palindromes if int(p) % k == 0]


def every_order(digits):
    # Each different order of the digits, once: put the next digit into every gap.
    orders = {""}
    for d in digits:
        orders = {order[:gap] + d + order[gap:] for order in orders for gap in range(len(order) + 1)}
    return sorted(orders)


def count_good_integers(n, k):
    palindromes = k_palindromes(n, k)
    good = set()
    for palindrome in palindromes:
        orders = every_order(palindrome)
        numbers = [order for order in orders if order[0] != "0"]
        skipped = len(orders) - len(numbers)
        before = len(good)
        good.update(numbers)
        added = len(good) - before
    return len(good)

def digits_at(k: int) -> list[int]:
    """The digits position k may take, counting positions from 1."""
    if k == 1:
        return [1, 4, 6, 8, 9]
    for i in range(2, k):
        if k % i == 0:
            return [0, 1, 4, 6, 8, 9]
    return [2, 3, 5, 7]


def count_special_digit_numbers(d: int, e: int, f: int) -> int:
    MOD = 10**9 + 7
    # Write every allowed prefix of d - 1 digits. Before any digit there is one, the empty prefix.
    prefixes = [0]
    for k in range(1, d):
        longer = []
        for prefix in prefixes:
            for digit in digits_at(k):
                longer.append(prefix * 10 + digit)
        prefixes = longer
    # Finish each prefix with every digit the last position may take.
    last_digits = digits_at(d)
    remainders = []
    count = 0
    for prefix in prefixes:
        for digit in last_digits:
            number = prefix * 10 + digit
            remainders.append(number % e)
            if number % e == f:
                count += 1
    return count % MOD

def at_most_n_given_digit_set(digits: list[str], n: int) -> int:
    # Build numbers one digit at a time. A number above n can't become a smaller one by adding digits, so drop it.
    count = 0
    frontier = list(digits)
    while frontier:
        tested = frontier
        passed = [s for s in tested if int(s) <= n]
        count += len(passed)
        frontier = [s + d for s in passed for d in digits]
    return count

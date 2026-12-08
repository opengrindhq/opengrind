def at_most_n_given_digit_set(digits: list[str], n: int) -> int:
    # Build numbers one digit at a time. A number above n can't become a smaller one by adding digits, so drop it.
    count = 0
    frontier = list(digits)
    while frontier:
        grown = []
        for s in frontier:
            if int(s) <= n:
                count += 1
                for d in digits:
                    grown.append(s + d)
        frontier = grown
    return count

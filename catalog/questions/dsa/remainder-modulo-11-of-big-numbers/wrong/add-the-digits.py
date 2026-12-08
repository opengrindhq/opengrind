def remainder_by_eleven(number):
    # Wrong on purpose: adds the digits, which only works for divisors such as 3 and 9.
    return sum(int(d) for d in number) % 11

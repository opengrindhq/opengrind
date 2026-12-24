def find_nth_digit(n: int) -> int:
    # The numbers with the same digit count form a group. The first is 1 to 9: nine numbers, one digit each.
    digits, count, start = 1, 9, 1
    while True:
        size = digits * count  # positions the group takes
        if n <= size:
            break
        n -= size  # now counted from the start of the next group
        digits += 1
        count *= 10
        start *= 10
    ahead = n - 1  # digits of the group that come before the wanted one
    before = ahead // digits  # whole numbers to pass
    place = ahead % digits  # digits of that number to pass
    number = start + before
    text = str(number)
    digit = int(text[place])
    return digit

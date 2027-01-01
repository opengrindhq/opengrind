def count_digit_times(low, high, digit, times):
    count = 0
    for n in range(low, high + 1):
        # Read n's digits from the last one, and count the copies of digit.
        copies = 0
        rest = n
        while rest > 0:
            if rest % 10 == digit:
                copies += 1
            rest //= 10
        if copies == times:
            count += 1
    return count

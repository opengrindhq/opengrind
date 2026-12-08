def count_digit_times(low, high, digit, times):
    # Wrong on purpose: counts numbers where the digit appears at least that many times, not exactly.
    count = 0
    target = str(digit)
    for n in range(low, high + 1):
        if str(n).count(target) >= times:
            count += 1
    return count

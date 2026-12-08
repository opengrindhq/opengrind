def count_digit_times(low, high, digit, times):
    count = 0
    target = str(digit)
    for n in range(low, high + 1):
        if str(n).count(target) == times:
            count += 1
    return count

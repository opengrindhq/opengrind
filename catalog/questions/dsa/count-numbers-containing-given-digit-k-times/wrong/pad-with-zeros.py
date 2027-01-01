def count_digit_times(low, high, digit, times):
    # Wrong on purpose: pads every number to the width of high, and counts the zeros in front as digits.
    width = len(str(high))
    count = 0
    for n in range(low, high + 1):
        padded = str(n).zfill(width)
        copies = padded.count(str(digit))
        if copies == times:
            count += 1
    return count

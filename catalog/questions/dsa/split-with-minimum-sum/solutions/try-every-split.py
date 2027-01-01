def split_num(num: int) -> int:
    # Smallest digit first, so each group of digits reads as the smallest number it can make.
    digits = sorted(str(num))
    # The smallest sum is never more than num itself.
    best = num
    # Bit i of mask says whether digit i goes to first. The last digit always goes to second.
    for mask in range(1, 2 ** (len(digits) - 1)):
        first = ""
        second = ""
        for i, digit in enumerate(digits):
            if (mask >> i) & 1:
                first += digit
            else:
                second += digit
        total = int(first) + int(second)
        best = min(best, total)
    return best

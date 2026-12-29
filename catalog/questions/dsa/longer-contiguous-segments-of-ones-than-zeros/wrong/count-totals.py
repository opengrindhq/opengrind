def check_zero_ones(s: str) -> bool:
    # Wrong on purpose: compares how many 1s and 0s there are, not the longest blocks.
    ones = 0
    zeros = 0
    for i in range(len(s)):
        ch = s[i]
        if ch == "1":
            ones += 1
        else:
            zeros += 1
    return ones > zeros

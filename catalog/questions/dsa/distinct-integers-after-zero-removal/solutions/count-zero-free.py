def distinct_after_zero_removal(n: int) -> int:
    digits = str(n)
    places = len(digits)
    # Numbers shorter than n are all below it, so each place can hold any of 1 to 9.
    shorter = 0
    for length in range(1, places):
        shorter += 9 ** length
    total = shorter
    for i in range(places):
        # Every place before this one matches n.
        digit = int(digits[i])
        if digit == 0:
            # No zero-free number can match n here, and any digit from 1 up is too big.
            return total
        smaller = digit - 1
        free = 9 ** (places - i - 1)
        added = smaller * free
        total += added
    # n has no zero, so n itself counts.
    total += 1
    return total

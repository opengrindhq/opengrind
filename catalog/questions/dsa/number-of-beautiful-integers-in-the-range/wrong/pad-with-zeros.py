def number_of_beautiful_integers(low: int, high: int, k: int) -> int:
    # Wrong on purpose: pads every number to the width of high, so leading zeros count as even digits.
    width = len(str(high))
    count = 0
    for x in range(low, high + 1):
        digits = str(x).zfill(width)
        even = sum(1 for ch in digits if ch in "02468")
        odd = width - even
        if even == odd and x % k == 0:
            count += 1
    return count

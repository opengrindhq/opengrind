def maximum_odd_binary_number(s: str) -> str:
    n = len(s)
    ones = s.count("1")
    bits = ["1"] * n  # the largest number with n bits, and it is odd
    while True:
        candidate = "".join(bits)
        count = candidate.count("1")
        if count == ones:
            return candidate
        # Step down to the next odd number: the last bit stays 1, and the bits before it go down by one.
        i = n - 2
        while bits[i] == "0":
            bits[i] = "1"
            i -= 1
        bits[i] = "0"

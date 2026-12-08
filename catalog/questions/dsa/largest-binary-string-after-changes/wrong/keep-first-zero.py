def maximum_binary_string(binary: str) -> str:
    # Wrong on purpose: the first zero never moves, and every other zero becomes a one.
    first_zero = binary.find("0")
    if first_zero == -1:
        return binary
    return "1" * first_zero + "0" + "1" * (len(binary) - first_zero - 1)

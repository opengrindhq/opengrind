def smallest_number(n: int) -> int:
    # Wrong on purpose: looks for the smallest full number strictly above n, so a full n is skipped.
    return (1 << (n + 1).bit_length()) - 1

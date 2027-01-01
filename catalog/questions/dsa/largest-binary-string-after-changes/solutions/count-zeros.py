def maximum_binary_string(binary: str) -> str:
    first_zero = -1
    zeros = 0
    lone = -1
    for i, ch in enumerate(binary):
        if ch == "0":
            if first_zero == -1:
                first_zero = i
            zeros += 1
            # Every zero so far but one can become a one. The one left over ends at this index.
            lone = first_zero + zeros - 1
    if first_zero == -1:
        return binary
    return "1" * lone + "0" + "1" * (len(binary) - lone - 1)

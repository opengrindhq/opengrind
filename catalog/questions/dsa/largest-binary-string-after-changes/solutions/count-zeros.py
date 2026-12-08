def maximum_binary_string(binary: str) -> str:
    first_zero = binary.find("0")
    if first_zero == -1:
        return binary
    # Every zero but one can become a one. The one left over ends at this index.
    lone = first_zero + binary.count("0") - 1
    return "1" * lone + "0" + "1" * (len(binary) - lone - 1)

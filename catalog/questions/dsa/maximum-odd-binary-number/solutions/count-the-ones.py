def maximum_odd_binary_number(s: str) -> str:
    ones = s.count("1")
    zeros = len(s) - ones
    # One 1 must close the number to keep it odd. The rest of the 1s lead, then the zeros.
    return "1" * (ones - 1) + "0" * zeros + "1"

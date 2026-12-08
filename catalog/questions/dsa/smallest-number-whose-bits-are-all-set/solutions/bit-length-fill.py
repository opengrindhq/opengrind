def smallest_number(n: int) -> int:
    # n needs n.bit_length() bits; filling all of them with ones gives the answer.
    return (1 << n.bit_length()) - 1

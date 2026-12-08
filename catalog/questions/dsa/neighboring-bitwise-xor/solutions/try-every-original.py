from itertools import product


def does_valid_array_exist(derived: list[int]) -> bool:
    n = len(derived)
    for bits in product((0, 1), repeat=n):
        if all(derived[i] == bits[i] ^ bits[(i + 1) % n] for i in range(n)):
            return True
    return False

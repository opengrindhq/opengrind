from itertools import product


def does_valid_array_exist(derived: list[int]) -> bool:
    n = len(derived)
    for bits in product((0, 1), repeat=n):
        # What this original gives. The last bit is paired with the first.
        made = [bits[i] ^ bits[(i + 1) % n] for i in range(n)]
        if made == derived:
            return True
    return False

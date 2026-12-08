from itertools import product


def valid_strings(n):
    result = []
    for bits in product("01", repeat=n):
        text = "".join(bits)
        if "00" not in text:
            result.append(text)
    return result

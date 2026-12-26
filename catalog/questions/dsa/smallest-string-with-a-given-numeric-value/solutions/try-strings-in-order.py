from itertools import product


def get_smallest_string(n: int, k: int) -> str:
    # Go through every string of length n in dictionary order and return the first one with the right total.
    for letters in product("abcdefghijklmnopqrstuvwxyz", repeat=n):
        if sum(ord(c) - ord("a") + 1 for c in letters) == k:
            return "".join(letters)
    return ""

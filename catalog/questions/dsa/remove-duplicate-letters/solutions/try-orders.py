from itertools import permutations


def remove_duplicate_letters(s):
    letters = sorted(set(s))
    for order in permutations(letters):
        candidate = "".join(order)
        it = iter(s)
        if all(ch in it for ch in candidate):
            return candidate

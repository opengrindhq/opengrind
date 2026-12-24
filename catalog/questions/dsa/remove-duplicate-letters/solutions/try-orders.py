from itertools import permutations


def remove_duplicate_letters(s: str) -> str:
    letters = sorted(set(s))
    for order in permutations(letters):
        candidate = "".join(order)
        found = ""  # the start of the candidate that we have met so far, in order
        spots = []  # where in s each of those letters stands
        for i, ch in enumerate(s):
            if found != candidate and ch == candidate[len(found)]:
                found += ch
                spots.append(i)
        if found == candidate:
            return candidate
    return ""

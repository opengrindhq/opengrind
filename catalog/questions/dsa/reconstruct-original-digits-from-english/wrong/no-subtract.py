from collections import Counter

LETTER = {0: "z", 1: "o", 2: "w", 3: "h", 4: "u", 5: "f", 6: "x", 7: "s", 8: "g", 9: "i"}


def original_digits(s: str) -> str:
    # Wrong on purpose: reads each digit from its letter, forgetting the letters that the words share.
    c = Counter(s)
    return "".join(str(d) * c[LETTER[d]] for d in range(10))

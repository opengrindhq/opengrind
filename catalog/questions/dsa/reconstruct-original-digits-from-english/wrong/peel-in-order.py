from collections import Counter

NAMES = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]


def original_digits(s: str) -> str:
    # Wrong on purpose: takes each digit word in order from zero to nine, whenever its letters are all left.
    left = Counter(s)
    out = []
    for d, name in enumerate(NAMES):
        need = Counter(name)
        while all(left[ch] >= k for ch, k in need.items()):
            left.subtract(need)
            out.append(str(d))
    return "".join(out)

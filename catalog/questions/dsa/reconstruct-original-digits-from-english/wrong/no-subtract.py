from collections import Counter

# The letter that settles each digit, from zero to nine.
LETTER = "zowhufxsgi"


def original_digits(s: str) -> str:
    # Wrong on purpose: settles every digit straight from its letter, forgetting that other words use some of them too.
    letters = Counter(s)
    return "".join(str(digit) * letters[LETTER[digit]] for digit in range(10))

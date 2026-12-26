from collections import Counter

# The letter that settles each digit, from zero to nine.
LETTER = "zowhufxsgi"
# The other digits whose words use that same letter.
OTHERS = [[], [0, 2, 4], [], [8], [], [4], [], [6], [], [5, 6, 8]]
# Every digit comes after its OTHERS, so their counts are known when it needs them.
ORDER = [0, 2, 4, 6, 8, 1, 3, 5, 7, 9]


def original_digits(s: str) -> str:
    letters = Counter(s)
    count = [0] * 10
    for digit in ORDER:
        letter = LETTER[digit]
        others = OTHERS[digit]
        total = letters[letter]
        taken = 0  # how many of this letter the other words use
        for other in others:
            taken += count[other]
        count[digit] = total - taken
    return "".join(str(digit) * count[digit] for digit in range(10))

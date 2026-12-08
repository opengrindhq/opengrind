def odd_letters(text: str) -> int:
    counts = {}
    for ch in text:
        counts[ch] = counts.get(ch, 0) + 1
    return sum(1 for v in counts.values() if v % 2 == 1)


def can_split(s: str) -> bool:
    # Wrong on purpose: each piece must have at most one odd letter, with nothing set aside.
    for cut in range(1, len(s)):
        if odd_letters(s[:cut]) <= 1 and odd_letters(s[cut:]) <= 1:
            return True
    return False

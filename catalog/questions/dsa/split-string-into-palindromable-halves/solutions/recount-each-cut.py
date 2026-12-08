def odd_letters(text: str) -> int:
    counts = {}
    for ch in text:
        counts[ch] = counts.get(ch, 0) + 1
    return sum(1 for v in counts.values() if v % 2 == 1)


def can_split(s: str) -> bool:
    for cut in range(1, len(s)):
        if odd_letters(s[:cut]) <= 2 and odd_letters(s[cut:]) <= 2:
            return True
    return False

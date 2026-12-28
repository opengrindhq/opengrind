from collections import Counter


def odd_letters(text: str) -> list[str]:
    counts = Counter(text)
    return [ch for ch in sorted(counts) if counts[ch] % 2 == 1]


def can_split(s: str) -> bool:
    for cut in range(1, len(s)):
        left_odd = odd_letters(s[:cut])
        right_odd = odd_letters(s[cut:])
        if len(left_odd) <= 2 and len(right_odd) <= 2:
            return True
    return False

def sort_vowels(s: str) -> str:
    # Wrong on purpose: only lowercase letters are treated as vowels, so uppercase vowels never move.
    chars = list(s)
    slots = [i for i, ch in enumerate(chars) if ch in "aeiou"]
    values = sorted(chars[i] for i in slots)
    for i, ch in zip(slots, values):
        chars[i] = ch
    return "".join(chars)

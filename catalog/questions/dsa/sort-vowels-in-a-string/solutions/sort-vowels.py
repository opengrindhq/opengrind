def sort_vowels(s: str) -> str:
    chars = list(s)
    slots = [i for i, ch in enumerate(chars) if ch in "AEIOUaeiou"]
    values = sorted(chars[i] for i in slots)
    for i, ch in zip(slots, values):
        chars[i] = ch
    return "".join(chars)

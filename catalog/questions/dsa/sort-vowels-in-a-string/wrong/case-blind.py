def sort_vowels(s: str) -> str:
    # Wrong on purpose: the vowels are sorted without regard to case, so 'a' and 'A' can swap order.
    chars = list(s)
    slots = [i for i, ch in enumerate(chars) if ch in "AEIOUaeiou"]
    values = sorted((chars[i] for i in slots), key=str.lower)
    for i, ch in zip(slots, values):
        chars[i] = ch
    return "".join(chars)

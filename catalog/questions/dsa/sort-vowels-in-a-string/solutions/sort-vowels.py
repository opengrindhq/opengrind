def sort_vowels(s: str) -> str:
    vowels = "AEIOUaeiou"
    slots = []  # the positions that hold a vowel
    found = []  # the vowel at each of those positions
    for i, ch in enumerate(s):
        if ch in vowels:
            slots.append(i)
            found.append(ch)
    values = sorted(found)  # by character code, so uppercase comes first
    chars = list(s)
    for slot, value in zip(slots, values):
        chars[slot] = value
    return "".join(chars)

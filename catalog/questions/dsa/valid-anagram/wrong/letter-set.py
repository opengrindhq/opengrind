def is_anagram(s: str, t: str) -> bool:
    # Wrong on purpose: keeps which letters appear, not how many times.
    letters_s = set()
    for letter in s:
        letters_s.add(letter)
    letters_t = set()
    for letter in t:
        letters_t.add(letter)
    return letters_s == letters_t

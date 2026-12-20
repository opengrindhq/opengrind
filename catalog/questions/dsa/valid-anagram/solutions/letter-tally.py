def is_anagram(s: str, t: str) -> bool:
    tally = [0] * 26  # one slot for each letter, a to z
    for letter in s:
        slot = ord(letter) - ord("a")
        tally[slot] += 1  # s has one more of this letter
    for letter in t:
        slot = ord(letter) - ord("a")
        tally[slot] -= 1  # t takes one of this letter back
    return all(count == 0 for count in tally)

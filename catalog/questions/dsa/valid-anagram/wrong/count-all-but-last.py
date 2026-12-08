def is_anagram(s: str, t: str) -> bool:
    # Wrong on purpose: the loop over the first word stops one letter early.
    tally = [0] * 26
    for letter in s[:-1]:
        tally[ord(letter) - ord("a")] += 1
    for letter in t:
        tally[ord(letter) - ord("a")] -= 1
    return all(count == 0 for count in tally)

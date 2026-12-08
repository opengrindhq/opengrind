def is_anagram(s: str, t: str) -> bool:
    tally = [0] * 26
    for letter in s:
        tally[ord(letter) - ord("a")] += 1
    for letter in t:
        tally[ord(letter) - ord("a")] -= 1
    return all(count == 0 for count in tally)

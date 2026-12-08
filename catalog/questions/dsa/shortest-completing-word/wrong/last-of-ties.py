def shortest_completing_word(license_plate: str, words: list[str]) -> str:
    # Wrong on purpose: a word of equal length replaces the answer, so the last shortest word wins.
    need = [0] * 26
    for ch in license_plate.lower():
        if "a" <= ch <= "z":
            need[ord(ch) - ord("a")] += 1
    best = None
    for word in words:
        have = [0] * 26
        for ch in word:
            have[ord(ch) - ord("a")] += 1
        if all(have[i] >= need[i] for i in range(26)):
            if best is None or len(word) <= len(best):
                best = word
    return best

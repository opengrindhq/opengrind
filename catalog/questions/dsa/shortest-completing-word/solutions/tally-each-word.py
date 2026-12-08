def shortest_completing_word(license_plate: str, words: list[str]) -> str:
    need = [0] * 26
    for ch in license_plate.lower():
        if "a" <= ch <= "z":
            need[ord(ch) - ord("a")] += 1
    best = None
    for word in words:
        # Only a strictly shorter word can replace the answer, so the first word of each length wins.
        if best is not None and len(word) >= len(best):
            continue
        have = [0] * 26
        for ch in word:
            have[ord(ch) - ord("a")] += 1
        if all(have[i] >= need[i] for i in range(26)):
            best = word
    return best

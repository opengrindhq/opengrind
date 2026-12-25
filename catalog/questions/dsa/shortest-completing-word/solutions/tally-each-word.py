def shortest_completing_word(license_plate: str, words: list[str]) -> str:
    need = [0] * 26  # how many of each letter the plate has
    for ch in license_plate:
        letter = ch.lower()
        if "a" <= letter <= "z":
            need[ord(letter) - ord("a")] += 1
    best = None
    for word in words:
        # Only a strictly shorter word can replace the best, so the first word of each length wins.
        shorter = best is None or len(word) < len(best)
        if not shorter:
            continue
        have = [0] * 26  # how many of each letter this word has
        for letter in word:
            have[ord(letter) - ord("a")] += 1
        completes = all(have[i] >= need[i] for i in range(26))
        if completes:
            best = word
    return best

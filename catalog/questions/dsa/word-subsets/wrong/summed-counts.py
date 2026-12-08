def word_subsets(words1: list[str], words2: list[str]) -> list[str]:
    # Wrong on purpose: adds up the letter counts of all of words2 instead of keeping the largest for each letter.
    need = [0] * 26
    for b in words2:
        for ch in b:
            need[ord(ch) - 97] += 1
    out = []
    for a in words1:
        have = [0] * 26
        for ch in a:
            have[ord(ch) - 97] += 1
        if all(have[c] >= need[c] for c in range(26)):
            out.append(a)
    return out

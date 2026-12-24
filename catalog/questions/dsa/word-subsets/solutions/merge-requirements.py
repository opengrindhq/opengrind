def word_subsets(words1: list[str], words2: list[str]) -> list[str]:
    # need[c]: the most copies of letter c that any single word in words2 asks for.
    need = [0] * 26
    for b in words2:
        counts = [0] * 26
        for ch in b:
            counts[ord(ch) - 97] += 1
        need = [max(need[c], counts[c]) for c in range(26)]

    out = []
    for a in words1:
        have = [0] * 26
        for ch in a:
            have[ord(ch) - 97] += 1
        ok = all(have[c] >= need[c] for c in range(26))  # enough copies of every letter
        if ok:
            out.append(a)
    return out

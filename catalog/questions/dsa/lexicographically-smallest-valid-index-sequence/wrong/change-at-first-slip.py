def smallest_valid_indices(word1: str, word2: str) -> list[int]:
    # Wrong on purpose: spend the one allowed change on the first mismatch, without checking the rest still fits.
    seq = []
    j = 0
    changed = False
    for i in range(len(word1)):
        if j == len(word2):
            break
        if word1[i] == word2[j]:
            seq.append(i)
            j += 1
        elif not changed:
            seq.append(i)
            j += 1
            changed = True
    return seq if j == len(word2) else []

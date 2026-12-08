def find_all_concatenated_words_in_a_dict(words):
    shorter = set()
    out = []
    for w in sorted(words, key=len):
        n = len(w)
        ok = [False] * (n + 1)
        ok[0] = True
        for i in range(1, n + 1):
            ok[i] = any(ok[j] and w[j:i] in shorter for j in range(i))
        if ok[n]:
            out.append(w)
        shorter.add(w)
    return out

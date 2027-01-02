def get_longest_subsequence(words: list[str], groups: list[int]) -> list[str]:
    # best[i] is the length of the longest pick that ends at word i. before[i] is the position picked just before it, or -1.
    best = []
    before = []
    end = 0
    for i in range(len(words)):
        best.append(1)
        before.append(-1)
        for j in range(i):
            if groups[j] != groups[i] and best[j] + 1 > best[i]:
                best[i] = best[j] + 1
                before[i] = j
        if best[i] > best[end]:
            end = i
    # Walk back from the end of the longest pick, then turn the words round.
    picked = []
    while end != -1:
        picked.append(words[end])
        end = before[end]
    picked.reverse()
    return picked

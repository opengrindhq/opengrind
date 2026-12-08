def num_matching_subseq(s: str, words: list[str]) -> int:
    # waiting[c]: (word index, how many letters matched so far) for each word that needs the letter c next.
    waiting: dict[str, list[tuple[int, int]]] = {}
    for c in "abcdefghijklmnopqrstuvwxyz":
        waiting[c] = []
    for w, word in enumerate(words):
        waiting[word[0]].append((w, 0))

    count = 0
    for ch in s:
        moving = waiting[ch]
        waiting[ch] = []
        for w, matched in moving:
            matched += 1
            if matched == len(words[w]):
                count += 1
            else:
                waiting[words[w][matched]].append((w, matched))
    return count

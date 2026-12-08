def find_longest_word(s: str, dictionary: list[str]) -> str:
    best = ""
    for word in dictionary:
        # A table of common subsequence lengths between s and the word.
        prev = [0] * (len(word) + 1)
        for letter in s:
            cur = [0]
            for j, target in enumerate(word, 1):
                if letter == target:
                    cur.append(prev[j - 1] + 1)
                else:
                    cur.append(max(prev[j], cur[j - 1]))
            prev = cur
        made = prev[len(word)] == len(word)
        if made and (len(word) > len(best) or (len(word) == len(best) and word < best)):
            best = word
    return best

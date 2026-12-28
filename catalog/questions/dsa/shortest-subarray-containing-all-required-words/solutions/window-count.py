def shortest_cover(words: list[str], required: list[str]) -> int:
    counts = {}
    covered = 0
    left = 0
    best = -1
    need = set(required)
    for right, word in enumerate(words):
        if word in need:
            counts[word] = counts.get(word, 0) + 1
            if counts[word] == 1:
                covered += 1
        length = right - left + 1
        while covered == len(need):
            if best == -1 or length < best:
                best = length
            out = words[left]
            if out in need:
                counts[out] -= 1
                if counts[out] == 0:
                    covered -= 1
            left += 1
            length -= 1
    return best

def expressive_words(s: str, words: list[str]) -> int:
    def runs(text: str) -> list[tuple[str, int]]:
        out = []
        for ch in text:
            if out and out[-1][0] == ch:
                out[-1] = (ch, out[-1][1] + 1)
            else:
                out.append((ch, 1))
        return out

    def stretches(groups, i, used):
        # Every string that the word's runs from index i on can grow into, within the length of s.
        if i == len(groups):
            yield ""
            return
        ch, n = groups[i]
        for size in range(n, len(s) - used + 1):
            if size == n or size >= 3:
                for rest in stretches(groups, i + 1, used + size):
                    yield ch * size + rest

    count = 0
    for word in words:
        if any(candidate == s for candidate in stretches(runs(word), 0, 0)):
            count += 1
    return count

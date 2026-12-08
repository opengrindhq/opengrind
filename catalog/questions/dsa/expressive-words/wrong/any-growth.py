def expressive_words(s: str, words: list[str]) -> int:
    def runs(text: str) -> list[tuple[str, int]]:
        out = []
        for ch in text:
            if out and out[-1][0] == ch:
                out[-1] = (ch, out[-1][1] + 1)
            else:
                out.append((ch, 1))
        return out

    target = runs(s)
    count = 0
    for word in words:
        current = runs(word)
        # Mistake: lets any run grow, even to only two letters.
        if len(current) == len(target) and all(
            c == d and m <= n for (c, m), (d, n) in zip(current, target)
        ):
            count += 1
    return count

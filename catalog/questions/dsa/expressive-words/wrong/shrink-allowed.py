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
        if len(current) != len(target):
            continue
        ok = True
        for (c, m), (d, n) in zip(current, target):
            # Mistake: a long target run accepts any word run, even one longer than it, which would need removals.
            if c != d or (m != n and n < 3):
                ok = False
                break
        if ok:
            count += 1
    return count

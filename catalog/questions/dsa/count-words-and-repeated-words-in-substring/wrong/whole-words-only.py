def report_words(text: str, start: int, end: int) -> list[str]:
    # Wrong on purpose: a word cut by the range is left out.
    words = []
    at = 0
    for word in text.split(" "):
        if word and at >= start and at + len(word) <= end:
            words.append(word)
        at += len(word) + 1
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    repeated = sorted(w for w, c in counts.items() if c > 1)
    return [str(len(words))] + repeated

def report_words(text: str, start: int, end: int) -> list[str]:
    # Wrong on purpose: the end index is treated as included.
    words = text[start:end + 1].split()
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    repeated = sorted(w for w, c in counts.items() if c > 1)
    return [str(len(words))] + repeated

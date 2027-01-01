def report_words(text: str, start: int, end: int) -> list[str]:
    words = text[start:end].split()
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    repeated = []
    for word, c in counts.items():
        if c > 1:
            repeated.append(word)
    repeated.sort()
    return [str(len(words))] + repeated

def report_words(text: str, start: int, end: int) -> list[str]:
    words = text[start:end].split()
    repeated = []
    for i, word in enumerate(words):
        count = 0
        for other in words:
            if other == word:
                count += 1
        if count > 1 and word not in repeated:
            repeated.append(word)
    repeated.sort()
    return [str(len(words))] + repeated

def strip_suffixes(text: str) -> str:
    endings = ('ing', 'ed', 'ly')
    words = text.split(' ')
    out = []
    for word in words:
        kept = word
        for ending in endings:
            before = len(word) - len(ending)  # letters in front of the ending
            if before > 0 and word.endswith(ending):
                kept = word[:before]
                break
        out.append(kept)
    return ' '.join(out)

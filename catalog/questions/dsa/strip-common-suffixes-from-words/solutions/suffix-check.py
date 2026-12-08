def strip_suffixes(text: str) -> str:
    endings = ('ing', 'ed', 'ly')
    words = []
    for word in text.split(' '):
        for ending in endings:
            if len(word) > len(ending) and word.endswith(ending):
                word = word[:-len(ending)]
                break
        words.append(word)
    return ' '.join(words)

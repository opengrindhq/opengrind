def strip_suffixes(text: str) -> str:
    # Wrong on purpose: removes last letters one at a time while they are e, d, l or y, never looking for a whole ending.
    words = text.split(' ')
    out = []
    for word in words:
        end = len(word)
        while end > 0 and word[end - 1] in 'edly':
            end -= 1
        out.append(word[:end])
    return ' '.join(out)

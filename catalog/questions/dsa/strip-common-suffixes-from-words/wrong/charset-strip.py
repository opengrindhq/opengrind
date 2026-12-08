def strip_suffixes(text: str) -> str:
    # Wrong on purpose: strips any trailing run of the letters e, d, l, y instead of the whole ending.
    return ' '.join(word.rstrip('edly') for word in text.split(' '))

def remove_vowels(text: str) -> str:
    # Wrong on purpose: only lowercase vowels are skipped.
    vowels = 'aeiou'
    out = []
    for ch in text:
        if ch not in vowels:
            out.append(ch)
    return ''.join(out)

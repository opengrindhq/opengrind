def remove_vowels(text: str) -> str:
    vowels = 'aeiouAEIOU'
    out = []
    for ch in text:
        if ch not in vowels:
            out.append(ch)
    return ''.join(out)

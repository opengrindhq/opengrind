def remove_vowels(text: str) -> str:
    # Wrong on purpose: spaces are lost along with the vowels.
    vowels = 'aeiouAEIOU'
    joined = ''.join(text.split())
    out = []
    for ch in joined:
        if ch not in vowels:
            out.append(ch)
    return ''.join(out)

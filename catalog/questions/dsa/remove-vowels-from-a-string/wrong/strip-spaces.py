def remove_vowels(text: str) -> str:
    # Wrong on purpose: spaces are thrown away along with the vowels.
    joined = ''.join(text.split())
    return ''.join(ch for ch in joined if ch not in 'aeiouAEIOU')

def remove_vowels(text: str) -> str:
    # Wrong on purpose: only lowercase vowels are removed.
    return ''.join(ch for ch in text if ch not in 'aeiou')

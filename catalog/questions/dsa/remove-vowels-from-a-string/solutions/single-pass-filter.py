def remove_vowels(text: str) -> str:
    vowels = 'aeiouAEIOU'
    return ''.join(ch for ch in text if ch not in vowels)

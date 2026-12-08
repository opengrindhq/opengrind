def first_longest_even_word(text: str) -> str:
    best = "00"
    best_len = 0
    for word in text.split():
        n = len(word)
        if n % 2 == 0 and n > best_len:
            best = word
            best_len = n
    return best

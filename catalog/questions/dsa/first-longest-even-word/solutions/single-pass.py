def first_longest_even_word(text: str) -> str:
    words = text.split()
    best_at = -1  # where the kept word is; -1 while there is none
    best_len = 0
    for i in range(len(words)):
        n = len(words[i])
        spare = n % 2  # 1 when one letter is left without a partner
        if spare == 0 and n > best_len:
            best_at = i
            best_len = n
    return "00" if best_at == -1 else words[best_at]

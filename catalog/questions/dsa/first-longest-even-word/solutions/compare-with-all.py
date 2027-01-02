def first_longest_even_word(text: str) -> str:
    words = text.split()
    for i in range(len(words)):
        n = len(words[i])
        spare = n % 2  # 1 when one letter is left without a partner
        if spare == 1:
            continue
        beaten_by = -1  # where a longer even word is; -1 while none is found
        for j in range(len(words)):
            m = len(words[j])
            if m % 2 == 0 and m > n:
                beaten_by = j
                break
        if beaten_by == -1:
            return words[i]
    return "00"

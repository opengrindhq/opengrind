def discount_prices(sentence: str, discount: int) -> str:
    keep = 100 - discount
    start = 0
    while start < len(sentence):
        end = start
        while end < len(sentence) and sentence[end] != " ":
            end += 1
        word = sentence[start:end]
        new_word = word
        is_price = word[0] == "$" and word[1:].isdigit()
        if is_price:
            cents = int(word[1:]) * keep
            new_word = f"${cents // 100}.{cents % 100:02d}"
            front = sentence[:start]
            back = sentence[end:]
            sentence = front + new_word + back  # copies every character
        start += len(new_word) + 1  # past the new word and its space
    return sentence

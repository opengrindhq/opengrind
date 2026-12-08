def discount_prices(sentence: str, discount: int) -> str:
    # Wrong on purpose: strips the zeros after the point, so a whole-dollar price loses its .00.
    keep = 100 - discount
    words = sentence.split(" ")
    for i, word in enumerate(words):
        if len(word) > 1 and word[0] == "$" and word[1:].isdigit():
            cents = int(word[1:]) * keep
            text = f"{cents // 100}.{cents % 100:02d}".rstrip("0").rstrip(".")
            words[i] = "$" + text
    return " ".join(words)

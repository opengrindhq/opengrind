def discount_prices(sentence: str, discount: int) -> str:
    keep = 100 - discount  # cents left of every dollar
    words = sentence.split(" ")
    for i, word in enumerate(words):
        digits = word[1:]
        is_price = word[0] == "$" and digits.isdigit()  # false when digits is empty
        if is_price:
            cents = int(digits) * keep
            dollars = cents // 100
            rest = cents % 100
            new_price = f"${dollars}.{rest:02d}"
            words[i] = new_price
    return " ".join(words)

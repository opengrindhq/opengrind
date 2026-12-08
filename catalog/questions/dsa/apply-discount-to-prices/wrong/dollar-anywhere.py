def discount_prices(sentence: str, discount: int) -> str:
    # Wrong on purpose: any word with a dollar sign and digits counts as a price, even "5$".
    keep = 100 - discount
    words = sentence.split(" ")
    for i, word in enumerate(words):
        digits = word.replace("$", "")
        if "$" in word and digits.isdigit():
            cents = int(digits) * keep
            words[i] = f"${cents // 100}.{cents % 100:02d}"
    return " ".join(words)

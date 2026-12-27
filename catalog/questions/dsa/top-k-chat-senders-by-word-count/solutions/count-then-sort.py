def top_k_senders(senders: list[str], texts: list[str], k: int) -> list[str]:
    totals: dict[str, int] = {}
    for sender, text in zip(senders, texts):
        words = 0
        in_word = False
        for c in text:
            if c == " ":
                in_word = False
            elif not in_word:  # the first character of a new word
                in_word = True
                words += 1
        totals[sender] = totals.get(sender, 0) + words

    def order(sender: str) -> tuple[int, str]:
        key = (-totals[sender], sender)  # higher total first, then the smaller name
        return key

    ranked = sorted(totals, key=order)
    top = ranked[:k]
    return top

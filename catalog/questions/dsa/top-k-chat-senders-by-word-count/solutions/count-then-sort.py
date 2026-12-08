def top_k_senders(senders: list[str], texts: list[str], k: int) -> list[str]:
    totals: dict[str, int] = {}
    for sender, text in zip(senders, texts):
        words = len([w for w in text.split(" ") if w])
        totals[sender] = totals.get(sender, 0) + words
    ranked = sorted(totals, key=lambda s: (-totals[s], s))
    return ranked[:k]

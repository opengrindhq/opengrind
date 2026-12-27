def top_k_senders(senders: list[str], texts: list[str], k: int) -> list[str]:
    # Wrong on purpose: extra spaces leave empty pieces behind, and each one is counted as a word.
    totals: dict[str, int] = {}
    for sender, text in zip(senders, texts):
        totals[sender] = totals.get(sender, 0) + len(text.split(" "))
    ranked = sorted(totals, key=lambda s: (-totals[s], s))
    return ranked[:k]

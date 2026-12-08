def top_k_senders(senders: list[str], texts: list[str], k: int) -> list[str]:
    # Wrong on purpose: ties keep the order in which the senders first appeared.
    totals: dict[str, int] = {}
    for sender, text in zip(senders, texts):
        totals[sender] = totals.get(sender, 0) + len([w for w in text.split(" ") if w])
    ranked = sorted(totals, key=lambda s: -totals[s])
    return ranked[:k]

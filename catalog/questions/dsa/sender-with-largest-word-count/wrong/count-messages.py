def largest_word_count(messages: list[str], senders: list[str]) -> str:
    # Wrong on purpose: counts messages instead of words.
    counts: dict[str, int] = {}
    for name in senders:
        counts[name] = counts.get(name, 0) + 1
    return max(counts, key=lambda name: (counts[name], name))

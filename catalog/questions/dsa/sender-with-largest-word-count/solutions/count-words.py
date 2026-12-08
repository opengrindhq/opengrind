def largest_word_count(messages: list[str], senders: list[str]) -> str:
    counts: dict[str, int] = {}
    for text, name in zip(messages, senders):
        counts[name] = counts.get(name, 0) + text.count(" ") + 1
    return max(counts, key=lambda name: (counts[name], name))

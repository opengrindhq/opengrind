def largest_word_count(messages: list[str], senders: list[str]) -> str:
    counts: dict[str, int] = {}
    for text, sender in zip(messages, senders):
        spaces = text.count(" ")
        words = spaces + 1  # one space between each word and the next
        counts[sender] = counts.get(sender, 0) + words

    best = ""
    best_count = 0
    for name, total in counts.items():
        if total > best_count or (total == best_count and name > best):
            best = name
            best_count = total
    return best

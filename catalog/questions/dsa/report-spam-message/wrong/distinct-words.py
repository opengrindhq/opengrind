def report_spam(message: list[str], banned_words: list[str]) -> bool:
    # Wrong on purpose: each banned word is counted once, however many times it shows up in the message.
    banned = set(banned_words)
    found = {word for word in message if word in banned}
    return len(found) >= 2

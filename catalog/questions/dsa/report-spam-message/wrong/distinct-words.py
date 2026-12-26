def report_spam(message: list[str], banned_words: list[str]) -> bool:
    # Wrong on purpose: each banned word is counted once, however many times it shows up in the message.
    banned = set(banned_words)
    found = set()
    for word in message:
        if word in banned:
            found.add(word)
    return len(found) >= 2

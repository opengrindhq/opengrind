def report_spam(message: list[str], banned_words: list[str]) -> bool:
    # Wrong on purpose: one banned word is treated as enough.
    banned = set(banned_words)
    return any(word in banned for word in message)

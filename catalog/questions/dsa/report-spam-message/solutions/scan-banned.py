def report_spam(message: list[str], banned_words: list[str]) -> bool:
    hits = 0
    for word in message:
        for banned in banned_words:
            if word == banned:
                hits += 1
                break
        if hits == 2:
            return True
    return False

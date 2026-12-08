def detect_capital_use(word):
    # Wrong on purpose: accepts any word with at most one capital, wherever it sits.
    return sum(1 for ch in word if ch.isupper()) <= 1

def find_secret_word(words, master):
    # Wrong on purpose: always guesses the first word left, without asking which guess splits the rest best.
    def overlap(a, b):
        return sum(x == y for x, y in zip(a, b))

    candidates = list(words)
    while candidates:
        guess = candidates[0]
        reply = master.guess(guess)
        if reply == 6:
            return
        candidates = [w for w in candidates if overlap(guess, w) == reply]

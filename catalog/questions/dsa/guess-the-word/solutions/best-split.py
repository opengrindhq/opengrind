def find_secret_word(words, master):
    def overlap(a, b):
        return sum(x == y for x, y in zip(a, b))

    candidates = list(words)
    while candidates:
        best, best_worst = None, None
        for g in candidates:
            # How many candidates would reply each count if g were guessed.
            buckets = [0] * 7
            for w in candidates:
                buckets[overlap(g, w)] += 1
            worst = max(buckets)
            if best_worst is None or worst < best_worst:
                best, best_worst = g, worst
        reply = master.guess(best)
        if reply == 6:
            return
        candidates = [w for w in candidates if overlap(best, w) == reply]

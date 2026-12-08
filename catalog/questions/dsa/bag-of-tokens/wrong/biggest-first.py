def bag_of_tokens_score(tokens, power):
    # Wrong on purpose: power always goes to the biggest token that can still be afforded.
    tokens = sorted(tokens)
    score = best = 0
    while True:
        affordable = [t for t in tokens if t <= power]
        if not affordable:
            break
        t = affordable[-1]
        tokens.remove(t)
        power -= t
        score += 1
        best = max(best, score)
    return best

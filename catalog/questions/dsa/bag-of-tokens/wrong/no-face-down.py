def bag_of_tokens_score(tokens, power):
    # Wrong on purpose: tokens are only ever played face-up, cheapest first.
    tokens = sorted(tokens)
    score = 0
    for t in tokens:
        if power < t:
            break
        power -= t
        score += 1
    return score

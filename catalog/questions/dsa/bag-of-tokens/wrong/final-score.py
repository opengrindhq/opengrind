def bag_of_tokens_score(tokens, power):
    # Wrong on purpose: sells even the last token and returns the score at the end.
    tokens = sorted(tokens)
    low, high = 0, len(tokens) - 1
    score = 0
    while low <= high:
        if power >= tokens[low]:
            power -= tokens[low]
            low += 1
            score += 1
        elif score > 0:
            power += tokens[high]
            high -= 1
            score -= 1
        else:
            break
    return score

def bag_of_tokens_score(tokens: list[int], power: int) -> int:
    ordered = sorted(tokens)
    low, high = 0, len(ordered) - 1
    score = best = 0
    while low <= high:
        cheapest, dearest = ordered[low], ordered[high]
        if power >= cheapest:
            power -= cheapest
            low += 1
            score += 1
            best = max(best, score)
        elif score > 0 and low < high:
            # dearest is at least cheapest, so the next pass buys this point back.
            power += dearest
            high -= 1
            score -= 1
        else:
            break
    return best

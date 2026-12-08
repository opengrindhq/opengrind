def bag_of_tokens_score(tokens: list[int], power: int) -> int:
    tokens = sorted(tokens)
    low, high = 0, len(tokens) - 1
    score = best = 0
    while low <= high:
        if power >= tokens[low]:
            power -= tokens[low]
            low += 1
            score += 1
            best = max(best, score)
        elif score > 0 and low < high:
            power += tokens[high]
            high -= 1
            score -= 1
        else:
            break
    return best

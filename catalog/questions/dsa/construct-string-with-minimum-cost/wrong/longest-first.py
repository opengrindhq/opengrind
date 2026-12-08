def minimum_cost(target, words, costs):
    # Wrong on purpose: at each spot it takes the longest word that fits, whatever it costs.
    total = 0
    i = 0
    while i < len(target):
        best_len, best_cost = 0, 0
        for word, cost in zip(words, costs):
            if len(word) > best_len and target.startswith(word, i):
                best_len, best_cost = len(word), cost
        if best_len == 0:
            return -1
        total += best_cost
        i += best_len
    return total

def minimum_length_encoding(words):
    unique = list(dict.fromkeys(words))  # each word once, in the order given
    total = 0
    for i, word in enumerate(unique):
        inside = False
        for j, other in enumerate(unique):
            if i != j and other.endswith(word):
                inside = True
                break
        if not inside:
            cost = len(word) + 1
            total += cost
    return total

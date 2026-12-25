def minimum_pushes(word):
    # Wrong on purpose: the keys go to letters in the order those letters first appear in the word.
    order = []
    counts = {}
    for ch in word:
        if ch not in counts:
            counts[ch] = 0
            order.append(ch)
        counts[ch] += 1
    total = 0
    for rank, ch in enumerate(order):
        count = counts[ch]
        presses = rank // 8 + 1
        cost = count * presses
        total += cost
    return total

# Wrong on purpose: takes each word, in list order, that fits with the letters already taken.
def max_length(arr):
    used = set()
    total = 0
    for w in arr:
        letters = set(w)
        if len(letters) == len(w) and not (letters & used):
            used |= letters
            total += len(w)
    return total

def minimum_pushes(word: str) -> int:
    loads = [0] * 8
    total = 0
    for ch in word:
        # Find the key with the fewest letters. On a tie, keep the first one.
        key = 0
        for k in range(1, 8):
            if loads[k] < loads[key]:
                key = k
        loads[key] += 1
        # The letter goes last on its key, so its place is the number of letters there now.
        pushes = loads[key]
        total += pushes
    return total

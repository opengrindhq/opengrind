def max_a(n: int) -> int:
    best = [0] * (n + 1)  # best[p]: the most A's after p presses
    for presses in range(1, n + 1):
        best[presses] = best[presses - 1] + 1  # one more A
        for start in range(1, presses - 2):
            kept = best[start]
            copies = presses - start - 1  # the text already there, plus one for each paste
            made = kept * copies
            best[presses] = max(best[presses], made)
    return best[n]

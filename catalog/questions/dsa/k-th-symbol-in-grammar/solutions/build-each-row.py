def kth_grammar(n: int, k: int) -> int:
    row = [0]
    for made in range(2, n + 1):
        built = []
        for symbol in row:
            built.append(symbol)      # the first of the pair is a copy
            built.append(1 - symbol)  # the second is the opposite
        row = built
    return row[k - 1]

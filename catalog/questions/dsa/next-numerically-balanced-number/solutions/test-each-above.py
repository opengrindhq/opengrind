def next_balanced_number(n: int) -> int:
    x = n
    while True:
        x += 1
        count = [0] * 10  # a fresh tally for every number
        for c in str(x):
            count[int(c)] += 1
        ok = True
        for d in range(10):
            if count[d] != 0 and count[d] != d:
                ok = False
                break
        if ok:
            return x

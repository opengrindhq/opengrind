def next_balanced_number(n: int) -> int:
    x = n
    while True:
        x += 1
        count = [0] * 10
        for c in str(x):
            count[int(c)] += 1
        ok = True
        # Wrong on purpose: the digit 0 is never checked, so zeros can appear any number of times.
        for d in range(1, 10):
            if count[d] != 0 and count[d] != d:
                ok = False
                break
        if ok:
            return x

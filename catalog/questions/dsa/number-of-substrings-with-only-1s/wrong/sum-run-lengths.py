def num_sub(s):
    total = 0
    run = 0
    for ch in s:
        if ch == "1":
            run += 1
        else:
            total += run
            run = 0
    total += run
    return total % 1_000_000_007

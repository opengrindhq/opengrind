def num_sub(s):
    run = 0
    total = 0
    for ch in s:
        run = run + 1 if ch == "1" else 0
        total += run
    return total % 1_000_000_007

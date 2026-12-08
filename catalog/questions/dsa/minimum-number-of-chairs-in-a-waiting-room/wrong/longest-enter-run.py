def minimum_chairs(s):
    best = 0
    run = 0
    for event in s:
        if event == "E":
            run += 1
            best = max(best, run)
        else:
            run = 0
    return best

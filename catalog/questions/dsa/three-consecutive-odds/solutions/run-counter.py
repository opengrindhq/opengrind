def three_consecutive_odds(arr):
    run = 0
    for x in arr:
        if x % 2 == 1:
            run += 1
            if run == 3:
                return True
        else:
            run = 0
    return False

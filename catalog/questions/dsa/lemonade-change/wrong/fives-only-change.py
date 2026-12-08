def lemonade_change(bills: list[int]) -> bool:
    # Wrong on purpose: a $20 is only paid back in three $5s, so the $10 bills are never used as change.
    fives = 0
    for bill in bills:
        if bill == 5:
            fives += 1
        elif bill == 10:
            if fives == 0:
                return False
            fives -= 1
        else:
            if fives < 3:
                return False
            fives -= 3
    return True

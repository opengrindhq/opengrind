def lemonade_change(bills: list[int]) -> bool:
    # Wrong on purpose: for a $20, pays back three $5s whenever it can, keeping the $10 bills.
    fives = tens = 0
    for bill in bills:
        if bill == 5:
            fives += 1
        elif bill == 10:
            if fives == 0:
                return False
            fives -= 1
            tens += 1
        else:
            if fives >= 3:
                fives -= 3
            elif tens > 0 and fives > 0:
                tens -= 1
                fives -= 1
            else:
                return False
    return True

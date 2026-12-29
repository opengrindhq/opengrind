def boots_help(n: int, p: int, x: int) -> int:
    pr = p / 100.0
    qr = (100 - p) / 100.0
    limit = x / 100.0

    def chance_at(spot: int) -> float:
        # The chance of ever landing on `spot`.
        if spot == 0:
            return 1.0
        by_two = 0.0
        by_three = 0.0
        if spot >= 2:
            jump = 2
            two_back = chance_at(spot - jump)
            by_two = two_back * pr
        if spot >= 3:
            jump = 3
            three_back = chance_at(spot - jump)
            by_three = three_back * qr
        chance = by_two + by_three
        return chance

    result = chance_at(n)
    return 1 if result > limit else 0

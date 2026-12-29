def min_hours(distance: int, battery: int) -> int:
    # One charge between every two walks is always enough: then no walk drops the battery.
    enough = distance - 1

    # The fewest charges any plan from here ends with.
    def plan(miles, run, battery, charges):
        if miles == distance:
            return charges
        best = distance
        for move in ("walk", "charge"):
            if move == "walk" and run <= battery:
                best = min(best, plan(miles + 1, run + 1, battery - run, charges))
            if move == "charge" and charges < enough:
                best = min(best, plan(miles, 0, battery + 1, charges + 1))
        return best

    return distance + plan(0, 0, battery, 0)

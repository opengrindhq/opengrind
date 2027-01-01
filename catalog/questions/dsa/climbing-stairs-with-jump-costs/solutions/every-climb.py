def min_climb_cost(stairs: int, cost_one: int, cost_two: int, cost_three: int) -> int:
    jumps = [(1, cost_one), (2, cost_two), (3, cost_three)]

    def cheapest_from(stair, after_long):
        # The least cost from this stair to the top. after_long: the jump that landed here was long.
        if stair >= stairs:
            return 0
        ways = []
        for jump, cost in jumps:
            if stair + jump > stairs:
                continue  # it would overshoot the top
            if jump > 1 and after_long:
                continue  # two long jumps in a row
            rest = cheapest_from(stair + jump, jump > 1)
            ways.append(cost + rest)
        answer = min(ways)
        return answer

    total = cheapest_from(0, False)  # from the ground, any jump may come first
    return total

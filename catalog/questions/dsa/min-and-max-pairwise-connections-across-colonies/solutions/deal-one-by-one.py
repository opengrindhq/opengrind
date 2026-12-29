def min_max_connections(m: int, n: int) -> list[int]:
    even = [0] * n   # houses in each colony, for the fewest landlines
    tower = [0] * n  # houses in each colony, for the most
    least = most = 0
    for house in range(1, m + 1):
        # Fewest: go round the colonies, so this one is never fuller than another.
        turn = (house - 1) % n
        low = even[turn]  # one landline to each house already there
        least += low
        even[turn] += 1
        # Most: one house in each colony first, then everyone joins the first colony.
        pick = house - 1 if house <= n else 0
        high = tower[pick]
        most += high
        tower[pick] += 1
    return [least, most]

def predict_party_victory(senate):
    seats = list(senate)
    while "R" in seats and "D" in seats:
        m = len(seats)
        banned = [False] * m
        for i in range(m):
            if banned[i]:
                continue
            # Ban the nearest opponent after this senator who still has a vote, wrapping round to the start.
            for step in range(1, m):
                j = (i + step) % m
                if not banned[j] and seats[j] != seats[i]:
                    banned[j] = True
                    break
        seats = [s for s, b in zip(seats, banned) if not b]
    return "Radiant" if "R" in seats else "Dire"

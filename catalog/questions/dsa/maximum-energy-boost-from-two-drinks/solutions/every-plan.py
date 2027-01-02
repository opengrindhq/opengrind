def max_energy_boost(energy_drink_a, energy_drink_b):
    # The most energy from hour 0 to this hour, when this hour's drink is `drink`.
    def best_ending(drink, hour):
        boost = energy_drink_a[hour] if drink == "A" else energy_drink_b[hour]
        other = "B" if drink == "A" else "A"
        before = 0
        for back in (1, 2):
            # One hour back we drank the same drink. Two hours back it was the other one.
            earlier = drink if back == 1 else other
            if hour >= back:
                before = max(before, best_ending(earlier, hour - back))
        total = boost + before
        return total

    last = len(energy_drink_a) - 1
    return max(best_ending("A", last), best_ending("B", last))

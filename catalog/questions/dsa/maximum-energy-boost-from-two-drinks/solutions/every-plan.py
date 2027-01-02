def max_energy_boost(energy_drink_a, energy_drink_b):
    # The most energy from hour 0 to this hour, when this hour's drink is `drink`.
    def best_ending(drink, hour):
        boost = energy_drink_a[hour] if drink == "A" else energy_drink_b[hour]
        other = "B" if drink == "A" else "A"
        best = boost
        for back in (1, 2):
            # One hour back we drank the same drink. Two hours back it was the other one.
            pick = drink if back == 1 else other
            then = hour - back
            if then >= 0:
                past = best_ending(pick, then)
                total = boost + past
                best = max(best, total)
        return best

    last = len(energy_drink_a) - 1
    ends_a = best_ending("A", last)
    ends_b = best_ending("B", last)
    return max(ends_a, ends_b)

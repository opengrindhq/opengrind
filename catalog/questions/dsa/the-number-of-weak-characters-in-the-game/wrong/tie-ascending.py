def number_of_weak_characters(properties):
    # Wrong on purpose: equal attacks are ordered by defense from low to high.
    ordered = sorted(properties, key=lambda p: (p[0], p[1]))
    weak = 0
    best_defense = 0
    for i in range(len(ordered) - 1, -1, -1):
        attack, defense = ordered[i]
        if defense < best_defense:
            weak += 1
        best_defense = max(best_defense, defense)
    return weak

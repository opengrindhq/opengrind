def number_of_weak_characters(properties: list[list[int]]) -> int:
    # Attack ascending; for equal attacks, defense descending.
    ordered = sorted(properties, key=lambda p: (p[0], -p[1]))
    weak = 0
    best_defense = 0
    for _, defense in reversed(ordered):
        if defense < best_defense:
            weak += 1
        best_defense = max(best_defense, defense)
    return weak

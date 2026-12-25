def number_of_weak_characters(properties: list[list[int]]) -> int:
    weak = 0
    for i in range(len(properties)):
        attack, defense = properties[i]
        for j in range(len(properties)):
            other_attack, other_defense = properties[j]
            if other_attack > attack and other_defense > defense:
                weak += 1  # one winner is enough, so stop looking
                break
    return weak

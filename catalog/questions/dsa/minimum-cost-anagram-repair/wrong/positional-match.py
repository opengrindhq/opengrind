def min_repair_cost(s: str, t: str) -> int:
    # Wrong on purpose: charges each mismatched position in place, as if letters could not move.
    vowels = 'aeiou'
    total = 0
    for a, b in zip(s, t):
        price = 0
        if a != b:
            price = 1 if (a in vowels) != (b in vowels) else 2
        total += price
    return total

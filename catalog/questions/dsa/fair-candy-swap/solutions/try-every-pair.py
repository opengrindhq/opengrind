def fair_candy_swap(alice_sizes: list[int], bob_sizes: list[int]) -> list[int]:
    gap = sum(alice_sizes) - sum(bob_sizes)
    for a in alice_sizes:
        for b in bob_sizes:
            # Swapping a for b changes Alice's total by b - a, and Bob's by a - b.
            if 2 * (a - b) == gap:
                return [a, b]
    return []

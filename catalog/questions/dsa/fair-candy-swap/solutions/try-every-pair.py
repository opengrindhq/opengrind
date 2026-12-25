def fair_candy_swap(alice_sizes: list[int], bob_sizes: list[int]) -> list[int]:
    alice_total = sum(alice_sizes)
    bob_total = sum(bob_sizes)
    gap = alice_total - bob_total
    for a in alice_sizes:
        for b in bob_sizes:
            # Alice loses a - b and Bob gains it, so the gap closes by twice that.
            moved = a - b
            closes = 2 * moved
            if closes == gap:
                return [a, b]
    return []

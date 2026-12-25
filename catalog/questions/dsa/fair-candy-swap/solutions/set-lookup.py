def fair_candy_swap(alice_sizes: list[int], bob_sizes: list[int]) -> list[int]:
    alice_total = sum(alice_sizes)
    bob_total = sum(bob_sizes)
    gap = alice_total - bob_total
    half_gap = gap // 2
    bob_set = set(bob_sizes)
    for a in alice_sizes:
        needed = a - half_gap
        in_bob = needed in bob_set
        if in_bob:
            return [a, needed]
    return []

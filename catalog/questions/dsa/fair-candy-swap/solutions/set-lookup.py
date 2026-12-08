def fair_candy_swap(alice_sizes: list[int], bob_sizes: list[int]) -> list[int]:
    half_gap = (sum(alice_sizes) - sum(bob_sizes)) // 2
    bob_set = set(bob_sizes)
    for a in alice_sizes:
        if a - half_gap in bob_set:
            return [a, a - half_gap]
    return []

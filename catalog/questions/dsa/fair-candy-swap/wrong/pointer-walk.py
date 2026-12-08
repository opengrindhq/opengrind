def fair_candy_swap(alice_sizes: list[int], bob_sizes: list[int]) -> list[int]:
    # Wrong on purpose: when the gap is too small it advances Bob's pointer, not Alice's.
    gap = sum(alice_sizes) - sum(bob_sizes)
    a_sorted = sorted(alice_sizes)
    b_sorted = sorted(bob_sizes)
    i = j = 0
    while i < len(a_sorted) and j < len(b_sorted):
        diff2 = 2 * (a_sorted[i] - b_sorted[j])
        if diff2 == gap:
            return [a_sorted[i], b_sorted[j]]
        if diff2 < gap:
            j += 1
        else:
            i += 1
    return []

def count_survivors(fishes: list[int]) -> int:
    # Wrong on purpose: judges each fish only against the fish originally before it, ignoring who was eaten.
    count = 1
    for i in range(1, len(fishes)):
        if fishes[i - 1] <= fishes[i]:
            count += 1
    return count

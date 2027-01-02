def find_fake_coin(prefix_sums: list[int]) -> int:
    for i in range(len(prefix_sums)):
        total = prefix_sums[i]
        if total == i:
            return i
    return -1

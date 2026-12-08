def find_fake_coin(prefix_sums: list[int]) -> int:
    # Wrong on purpose: look for a repeated neighbour. Index 0 has no earlier neighbour, so it is never found.
    for i in range(1, len(prefix_sums)):
        if prefix_sums[i] == prefix_sums[i - 1]:
            return i
    return -1

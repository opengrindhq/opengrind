def number_of_alternating_groups(colors: list[int], k: int) -> int:
    n = len(colors)
    count = 0
    for start in range(n):
        alternates = True
        # A group of k tiles has k - 1 neighbour pairs.
        for t in range(k - 1):
            tile = (start + t) % n
            after = (start + t + 1) % n
            if colors[tile] == colors[after]:
                alternates = False
                break
        if alternates:
            count += 1
    return count

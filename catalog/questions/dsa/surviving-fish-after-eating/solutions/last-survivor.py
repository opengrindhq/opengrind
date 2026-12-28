def count_survivors(fishes: list[int]) -> int:
    count = 1  # nothing is left of the first fish, so nothing can eat it
    last = fishes[0]  # the size of the last survivor so far
    for i in range(1, len(fishes)):
        size = fishes[i]
        if last > size:  # the last survivor eats this fish and stays where it is
            continue
        last = size
        count += 1
    return count

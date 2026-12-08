def count_survivors(fishes: list[int]) -> int:
    count = 1
    last = fishes[0]
    for size in fishes[1:]:
        if last > size:
            continue
        last = size
        count += 1
    return count

def maximum_beauty(flowers: list[int], new_flowers: int, target: int, full: int, partial: int) -> int:
    flowers = sorted(flowers)
    budget = new_flowers
    rest = len(flowers)
    while rest > 0 and max(0, target - flowers[rest - 1]) <= budget:
        budget -= max(0, target - flowers[rest - 1])
        rest -= 1
    complete = len(flowers) - rest
    if rest == 0:
        return complete * full
    level = flowers[0]
    while level + 1 < target and sum(max(0, level + 1 - f) for f in flowers[:rest]) <= budget:
        level += 1
    return complete * full + level * partial

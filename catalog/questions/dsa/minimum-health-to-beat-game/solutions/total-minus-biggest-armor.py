def min_health(damage: list[int], armor: int) -> int:
    total = 0
    biggest = 0
    for hit in damage:
        total += hit
        biggest = max(biggest, hit)
    saved = min(armor, biggest)
    return total - saved + 1

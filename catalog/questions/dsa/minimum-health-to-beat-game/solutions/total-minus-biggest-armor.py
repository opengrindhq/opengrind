def min_health(damage: list[int], armor: int) -> int:
    return sum(damage) - min(armor, max(damage)) + 1

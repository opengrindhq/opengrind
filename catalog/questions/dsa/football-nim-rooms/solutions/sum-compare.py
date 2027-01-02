def can_first_player_win(room1: list[int], room2: list[int]) -> bool:
    total1 = total2 = 0
    for size in room1:
        total1 += size
    for size in room2:
        total2 += size
    return total1 != total2

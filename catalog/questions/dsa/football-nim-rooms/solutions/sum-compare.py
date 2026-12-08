def can_first_player_win(room1: list[int], room2: list[int]) -> bool:
    return sum(room1) != sum(room2)

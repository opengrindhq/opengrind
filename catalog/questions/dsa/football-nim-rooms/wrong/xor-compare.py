def can_first_player_win(room1: list[int], room2: list[int]) -> bool:
    # Wrong on purpose: applies Nim's XOR test to each room.
    a = 0
    for x in room1:
        a ^= x
    b = 0
    for x in room2:
        b ^= x
    return a != b

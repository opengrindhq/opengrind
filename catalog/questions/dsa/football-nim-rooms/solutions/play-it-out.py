def can_first_player_win(room1: list[int], room2: list[int]) -> bool:
    return first_outlasts(room1, room2) or first_outlasts(room2, room1)


def first_outlasts(first_room: list[int], second_room: list[int]) -> bool:
    first_left = list(first_room)
    second_left = list(second_room)
    while take_one(first_left):
        if not take_one(second_left):
            return True  # the second player can't move
    return False  # the first player can't move


def take_one(baskets: list[int]) -> bool:
    while baskets and baskets[-1] <= 0:
        baskets.pop()  # this basket is empty
    if not baskets:
        return False
    baskets[-1] -= 1
    return True

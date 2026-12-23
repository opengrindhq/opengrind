def find_the_winner(n: int, k: int) -> int:
    # seat is the winner's place, counted from 0 at the round's first friend.
    seat = 0
    for size in range(2, n + 1):
        # In a circle one friend bigger, the same friend sits k seats further on.
        moved = seat + k
        seat = moved % size
    return seat + 1

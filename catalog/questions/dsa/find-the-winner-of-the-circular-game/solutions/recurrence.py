def find_the_winner(n: int, k: int) -> int:
    # seat is the winner's position, counted from 0, in a circle of size `size`.
    seat = 0
    for size in range(2, n + 1):
        seat = (seat + k) % size
    return seat + 1

def find_the_winner(n: int, k: int) -> int:
    alive = [True] * n
    seat = 0
    remaining = n
    while remaining > 1:
        # Counts every seat around the circle, including seats whose friend has left.
        for _ in range(k - 1):
            seat = (seat + 1) % n
        while not alive[seat]:
            seat = (seat + 1) % n
        alive[seat] = False
        remaining -= 1
        while not alive[seat]:
            seat = (seat + 1) % n
    return seat + 1

class SeatManager:
    def __init__(self, n: int):
        self.taken = [False] * (n + 1)

    def reserve(self) -> int:
        seat = 1
        while self.taken[seat]:
            seat += 1
        self.taken[seat] = True
        return seat

    def unreserve(self, seat_number: int) -> None:
        self.taken[seat_number] = False

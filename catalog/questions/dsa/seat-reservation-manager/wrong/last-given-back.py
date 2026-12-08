class SeatManager:
    def __init__(self, n: int):
        self.next_untouched = 1
        self.given_back = []

    def reserve(self) -> int:
        # Wrong on purpose: reuses the seat given back most recently, not the lowest one.
        if self.given_back:
            return self.given_back.pop()
        seat = self.next_untouched
        self.next_untouched += 1
        return seat

    def unreserve(self, seat_number: int) -> None:
        self.given_back.append(seat_number)

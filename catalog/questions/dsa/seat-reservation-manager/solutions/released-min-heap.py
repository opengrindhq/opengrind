import heapq


class SeatManager:
    def __init__(self, n: int):
        self.next_untouched = 1  # the lowest seat nobody has taken yet
        self.given_back = []     # min-heap of seats that were taken and then given back

    def reserve(self) -> int:
        if self.given_back:
            return heapq.heappop(self.given_back)
        seat = self.next_untouched
        self.next_untouched += 1
        return seat

    def unreserve(self, seat_number: int) -> None:
        heapq.heappush(self.given_back, seat_number)

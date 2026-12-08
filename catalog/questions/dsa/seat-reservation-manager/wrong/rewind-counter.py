import heapq


class SeatManager:
    def __init__(self, n: int):
        self.next_untouched = 1
        self.given_back = []

    def reserve(self) -> int:
        if self.given_back:
            return heapq.heappop(self.given_back)
        seat = self.next_untouched
        self.next_untouched += 1
        return seat

    def unreserve(self, seat_number: int) -> None:
        # Wrong on purpose: moves the counter back to the given-back seat, so seats above it that are still taken
        # get handed out a second time.
        heapq.heappush(self.given_back, seat_number)
        self.next_untouched = min(self.next_untouched, seat_number)

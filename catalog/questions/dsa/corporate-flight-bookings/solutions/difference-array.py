def corp_flight_bookings(bookings: list[list[int]], n: int) -> list[int]:
    # Index f is flight f, and index 0 stays unused. Slot n + 1 is for bookings that end at flight n.
    diff = [0] * (n + 2)
    for first, last, seats in bookings:
        diff[first] += seats
        after = last + 1  # the first flight the booking doesn't cover
        diff[after] -= seats
    answer = []
    total = 0
    for flight in range(1, n + 1):
        total += diff[flight]
        answer.append(total)
    return answer

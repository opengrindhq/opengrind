def corp_flight_bookings(bookings: list[list[int]], n: int) -> list[int]:
    # Index f is flight f. The spare slot n + 1 takes back the seats of bookings that end at flight n.
    diff = [0] * (n + 2)
    for first, last, seats in bookings:
        diff[first] += seats
        diff[last + 1] -= seats
    answer = []
    total = 0
    for flight in range(1, n + 1):
        total += diff[flight]
        answer.append(total)
    return answer

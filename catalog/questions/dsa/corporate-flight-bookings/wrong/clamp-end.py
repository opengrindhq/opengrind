def corp_flight_bookings(bookings: list[list[int]], n: int) -> list[int]:
    # Wrong on purpose: the list has n slots, and a booking that ends at flight n takes its seats back at flight n itself.
    diff = [0] * n
    for first, last, seats in bookings:
        diff[first - 1] += seats
        diff[min(last, n - 1)] -= seats
    answer = []
    total = 0
    for flight in range(n):
        total += diff[flight]
        answer.append(total)
    return answer

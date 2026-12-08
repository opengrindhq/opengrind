def corp_flight_bookings(bookings: list[list[int]], n: int) -> list[int]:
    answer = [0] * n
    for first, last, seats in bookings:
        for flight in range(first, last + 1):
            answer[flight - 1] += seats
    return answer

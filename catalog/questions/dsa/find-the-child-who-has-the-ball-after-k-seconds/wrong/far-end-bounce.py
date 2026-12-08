def number_of_child(n: int, k: int) -> int:
    trip = 2 * n
    place = k % trip
    return place if place < n else trip - 1 - place

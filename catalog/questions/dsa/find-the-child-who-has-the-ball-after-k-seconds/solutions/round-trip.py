def number_of_child(n: int, k: int) -> int:
    trip = 2 * (n - 1)
    place = k % trip
    return place if place <= n - 1 else trip - place

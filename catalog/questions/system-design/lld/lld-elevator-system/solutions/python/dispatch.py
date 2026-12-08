class NearestCar:
    """Picks the car with the lowest cost, and the lowest id on a tie."""

    def pick(self, cars, floor):
        return min(cars, key=lambda car: (car.cost(floor), car.id))


class LeastBusy:
    """Picks the car with the fewest stops, then the lowest cost, then the lowest id."""

    def pick(self, cars, floor):
        return min(cars, key=lambda car: (car.load(), car.cost(floor), car.id))

class Car:
    """One car: where it is now and every reservation made on it."""

    def __init__(self, plate, car_class, branch):
        self.plate = plate
        self.car_class = car_class
        self.branch = branch
        self.bookings = []

    def is_free(self, start, end):
        return not any(r.active() and r.overlaps(start, end) for r in self.bookings)


class Fleet:
    """All the cars, and the branches that have had one."""

    def __init__(self):
        self.cars = {}
        self.branches = set()

    def add(self, plate, car_class, branch):
        if not plate or not car_class or not branch or plate in self.cars:
            return False
        self.cars[plate] = Car(plate, car_class, branch)
        self.branches.add(branch)
        return True

    def free_cars(self, car_class, branch, start, end):
        """The free cars at this branch now, lowest plate first."""
        if start < 0 or end <= start:
            return []
        found = []
        for plate in sorted(self.cars):
            car = self.cars[plate]
            if car.car_class == car_class and car.branch == branch and car.is_free(start, end):
                found.append(car)
        return found

    def first_free(self, car_class, branch, start, end):
        found = self.free_cars(car_class, branch, start, end)
        return found[0] if found else None

    def knows_branch(self, branch):
        return branch in self.branches

    def location_of(self, plate):
        car = self.cars.get(plate)
        return "" if car is None else car.branch

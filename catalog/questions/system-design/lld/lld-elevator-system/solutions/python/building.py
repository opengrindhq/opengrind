from car import Car
from dispatch import LeastBusy, NearestCar


class Building:
    """Owns the cars and the rule that picks a car for a call."""

    def __init__(self, floors, car_count):
        self.floors = floors
        self.cars = [Car(i) for i in range(car_count)]
        self.policies = {"nearest": NearestCar(), "least-busy": LeastBusy()}
        self.dispatcher = self.policies["nearest"]

    def _car(self, car_id):
        return self.cars[car_id] if 0 <= car_id < len(self.cars) else None

    def _valid_floor(self, floor):
        return 0 <= floor < self.floors

    def press(self, car_id, floor):
        car = self._car(car_id)
        if car is None or not self._valid_floor(floor):
            return False
        return car.press(floor)

    def request(self, floor):
        if not self._valid_floor(floor):
            return -1
        car = self.dispatcher.pick(self.cars, floor)
        car.press(floor)
        return car.id

    def tick(self):
        for car in self.cars:
            car.step()

    def floor_of(self, car_id):
        car = self._car(car_id)
        return -1 if car is None else car.floor

    def direction_of(self, car_id):
        car = self._car(car_id)
        return "" if car is None else car.direction.value

    def pending_of(self, car_id):
        car = self._car(car_id)
        return [] if car is None else car.order()

    def set_policy(self, name):
        policy = self.policies.get(name)
        if policy is None:
            return False
        self.dispatcher = policy
        return True

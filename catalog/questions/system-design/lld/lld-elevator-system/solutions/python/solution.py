from building import Building


class ElevatorSystem:
    """The class the tests call. It only passes calls along to the building."""

    def __init__(self, floors, cars):
        self.building = Building(floors, cars)

    def press(self, car, floor):
        return self.building.press(car, floor)

    def tick(self):
        self.building.tick()

    def floor_of(self, car):
        return self.building.floor_of(car)

    def direction_of(self, car):
        return self.building.direction_of(car)

    def pending(self, car):
        return self.building.pending_of(car)

    def request_car(self, floor):
        return self.building.request(floor)

    def set_policy(self, name):
        return self.building.set_policy(name)

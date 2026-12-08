class ParkingSystem:
    # Wrong on purpose: a car may also take a free space of a larger size.
    def __init__(self, big, medium, small):
        self.free = [big, medium, small]

    def add_car(self, car_type):
        for index in range(car_type - 1, -1, -1):
            if self.free[index] > 0:
                self.free[index] -= 1
                return True
        return False

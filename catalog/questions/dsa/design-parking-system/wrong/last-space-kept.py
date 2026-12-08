class ParkingSystem:
    # Wrong on purpose: the last free space of a size is never marked as taken.
    def __init__(self, big, medium, small):
        self.free = [big, medium, small]

    def add_car(self, car_type):
        index = car_type - 1
        if self.free[index] > 1:
            self.free[index] -= 1
            return True
        return self.free[index] == 1

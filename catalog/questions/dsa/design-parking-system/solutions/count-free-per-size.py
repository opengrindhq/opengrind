class ParkingSystem:
    def __init__(self, big, medium, small):
        self.free = [big, medium, small]

    def add_car(self, car_type):
        # Car types start at 1, so the count for a type is one place earlier in the list.
        index = car_type - 1
        if self.free[index] > 0:
            self.free[index] -= 1
            return True
        return False

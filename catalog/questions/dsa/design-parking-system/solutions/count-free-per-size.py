class ParkingSystem:
    def __init__(self, big, medium, small):
        self.free = [big, medium, small]

    def add_car(self, car_type):
        if self.free[car_type - 1] > 0:
            self.free[car_type - 1] -= 1
            return True
        return False

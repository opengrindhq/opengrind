class ParkingSystem:
    def __init__(self, big, medium, small):
        self.capacity = [big, medium, small]
        self.parked = []

    def add_car(self, car_type):
        if self.parked.count(car_type) < self.capacity[car_type - 1]:
            self.parked.append(car_type)
            return True
        return False

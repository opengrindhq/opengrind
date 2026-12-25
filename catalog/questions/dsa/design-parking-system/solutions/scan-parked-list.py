class ParkingSystem:
    def __init__(self, big, medium, small):
        self.capacity = [big, medium, small]
        self.parked = []

    def add_car(self, car_type):
        # Car types start at 1, so the spaces for a type are one place earlier in the list.
        index = car_type - 1
        limit = self.capacity[index]
        taken = self.parked.count(car_type)
        if taken < limit:
            self.parked.append(car_type)
            return True
        return False

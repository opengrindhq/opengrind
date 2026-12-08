BOOKED = "booked"
PICKED = "picked"
RETURNED = "returned"
CANCELLED = "cancelled"


class Reservation:
    """One reservation: a car held for the days start up to end, and where it is in its life."""

    def __init__(self, id, customer, car, branch, start, end):
        self.id = id
        self.customer = customer
        self.car = car
        self.branch = branch
        self.start = start
        self.end = end
        self.state = BOOKED

    def active(self):
        return self.state in (BOOKED, PICKED)

    def overlaps(self, start, end):
        return self.start < end and start < self.end


class Bookings:
    """Makes reservations and moves them through their states."""

    def __init__(self, fleet):
        self.fleet = fleet
        self.reservations = {}

    def reserve(self, customer, car_class, branch, start, end):
        if not customer:
            return None
        car = self.fleet.first_free(car_class, branch, start, end)
        if car is None:
            return None
        reservation = Reservation(f"R-{len(self.reservations) + 1}", customer, car, branch, start, end)
        car.bookings.append(reservation)
        self.reservations[reservation.id] = reservation
        return reservation

    def get(self, reservation_id):
        return self.reservations.get(reservation_id)

    def cancel(self, reservation_id):
        reservation = self.get(reservation_id)
        if reservation is None or reservation.state != BOOKED:
            return False
        reservation.state = CANCELLED
        return True

    def pick_up(self, reservation_id, day):
        reservation = self.get(reservation_id)
        if reservation is None or reservation.state != BOOKED:
            return ""
        if day < reservation.start or day >= reservation.end or reservation.car.branch != reservation.branch:
            return ""
        reservation.state = PICKED
        return reservation.car.plate

    def return_car(self, reservation_id, branch):
        reservation = self.get(reservation_id)
        if reservation is None or reservation.state != PICKED or not self.fleet.knows_branch(branch):
            return False
        reservation.car.branch = branch
        reservation.state = RETURNED
        return True

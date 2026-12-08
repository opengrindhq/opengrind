from registry import Registry


class Registrar:
    """The class the tests call. It only passes calls along to the registry."""

    def __init__(self):
        self.registry = Registry()

    def add_course(self, code, seats):
        return self.registry.add_course(code, seats)

    def enrol(self, student, code):
        return self.registry.enrol(student, code)

    def seats_left(self, code):
        return self.registry.seats_left(code)

    def roster(self, code):
        return self.registry.roster(code)

    def enrolled_in(self, student):
        return self.registry.enrolled_in(student)

    def set_slot(self, code, day, start, end):
        return self.registry.set_slot(code, day, start, end)

    def add_prerequisite(self, code, required):
        return self.registry.add_prerequisite(code, required)

    def complete(self, student, code):
        return self.registry.complete(student, code)

    def join_waitlist(self, student, code):
        return self.registry.join_waitlist(student, code)

    def drop(self, student, code):
        return self.registry.drop(student, code)

    def waitlist(self, code):
        return self.registry.waitlist(code)

    def set_credits(self, code, credits):
        return self.registry.set_credits(code, credits)

    def set_credit_cap(self, cap):
        self.registry.set_credit_cap(cap)

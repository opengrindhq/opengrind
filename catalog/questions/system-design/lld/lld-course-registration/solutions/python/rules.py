class RuleChain:
    """Runs the rules in order and answers with the first refusal, or None when the student may enrol."""

    def __init__(self, rules):
        self.rules = rules

    def first_refusal(self, student, course):
        for rule in self.rules:
            refusal = rule.check(student, course)
            if refusal is not None:
                return refusal
        return None


class Prerequisites:
    """Refuses a student who has not completed every course the course needs."""

    def check(self, student, course):
        for required in course.prerequisites:
            if required not in student.completed:
                return "missing-prerequisite"
        return None


class NoClash:
    """Refuses a course that meets at the same time as one the student is enrolled in."""

    def check(self, student, course):
        for other in student.enrolled:
            if other.slot is not None and course.slot is not None and other.slot.clashes(course.slot):
                return "clash"
        return None


class CreditCap:
    """Refuses a course that would take the student past the cap. A cap of 0 means no cap."""

    def __init__(self):
        self.cap = 0

    def set_cap(self, cap):
        self.cap = cap if cap >= 1 else 0

    def check(self, student, course):
        if self.cap > 0 and student.credit_load() + course.credits > self.cap:
            return "credit-cap"
        return None

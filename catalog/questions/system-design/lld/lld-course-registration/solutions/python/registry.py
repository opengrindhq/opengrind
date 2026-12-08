from models import Course, Slot, Student
from rules import CreditCap, NoClash, Prerequisites, RuleChain


class Registry:
    """Owns the courses and students and runs every enrolment, so each rule is checked in one place."""

    def __init__(self):
        self.courses = {}
        self.students = {}
        self.credit_cap = CreditCap()
        self.rules = RuleChain([Prerequisites(), NoClash(), self.credit_cap])

    def add_course(self, code, seats):
        if not code or seats < 1 or code in self.courses:
            return False
        self.courses[code] = Course(code, seats)
        return True

    def set_slot(self, code, day, start, end):
        course = self.courses.get(code)
        if course is None or day < 1 or day > 5 or start < 0 or start >= end or end > 1440:
            return False
        course.slot = Slot(day, start, end)
        return True

    def add_prerequisite(self, code, required):
        course = self.courses.get(code)
        if course is None or required not in self.courses or code == required or required in course.prerequisites:
            return False
        course.prerequisites.append(required)
        return True

    def set_credits(self, code, credits):
        course = self.courses.get(code)
        if course is None or credits < 1 or credits > 12:
            return False
        course.credits = credits
        return True

    def set_credit_cap(self, cap):
        self.credit_cap.set_cap(cap)

    def complete(self, student, code):
        if not student or code not in self.courses:
            return False
        done = self._student_of(student).completed
        if code in done:
            return False
        done.add(code)
        return True

    def enrol(self, name, code):
        if not name:
            return "invalid-student"
        course = self.courses.get(code)
        if course is None:
            return "unknown-course"
        student = self._student_of(name)
        if course in student.enrolled:
            return "already-enrolled"
        refusal = self.rules.first_refusal(student, course)
        if refusal is not None:
            return refusal
        if course.is_full():
            return "full"
        self._seat(student, course)
        return "enrolled"

    def join_waitlist(self, name, code):
        if not name:
            return "invalid-student"
        course = self.courses.get(code)
        if course is None:
            return "unknown-course"
        student = self._student_of(name)
        if course in student.enrolled:
            return "already-enrolled"
        if student in course.waiting:
            return "already-waiting"
        refusal = self.rules.first_refusal(student, course)
        if refusal is not None:
            return refusal
        if not course.is_full():
            return "not-full"
        course.waiting.append(student)
        return "waitlisted"

    def drop(self, name, code):
        course = self.courses.get(code)
        student = self.students.get(name)
        if course is None or student is None:
            return False
        if course in student.enrolled:
            student.enrolled.remove(course)
            course.roster.remove(student)
            self._fill_seats(course)
            return True
        if student in course.waiting:
            course.waiting.remove(student)
            return True
        return False

    def seats_left(self, code):
        course = self.courses.get(code)
        return -1 if course is None else course.seats_left()

    def roster(self, code):
        course = self.courses.get(code)
        return [] if course is None else [s.name for s in course.roster]

    def waitlist(self, code):
        course = self.courses.get(code)
        return [] if course is None else [s.name for s in course.waiting]

    def enrolled_in(self, name):
        student = self.students.get(name)
        return [] if student is None else sorted(c.code for c in student.enrolled)

    def _student_of(self, name):
        if name not in self.students:
            self.students[name] = Student(name)
        return self.students[name]

    def _seat(self, student, course):
        course.roster.append(student)
        student.enrolled.append(course)
        if student in course.waiting:
            course.waiting.remove(student)

    def _fill_seats(self, course):
        for waiting in list(course.waiting):
            if course.is_full():
                break
            if self.rules.first_refusal(waiting, course) is None:
                self._seat(waiting, course)

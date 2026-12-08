import bisect


class ExamRoom:
    # Wrong on purpose: never considers the last seat of the row.
    def __init__(self, n):
        self.n = n
        self.students = []

    def seat(self):
        s = self.students
        if not s:
            p = 0
        else:
            best, p = -1, -1
            if s[0] > 0:
                best, p = s[0], 0
            for a, b in zip(s, s[1:]):
                if b - a >= 2 and (b - a) // 2 > best:
                    best, p = (b - a) // 2, a + (b - a) // 2
        bisect.insort(s, p)
        return p

    def leave(self, p):
        self.students.remove(p)

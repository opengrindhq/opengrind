import bisect


class ExamRoom:
    def __init__(self, n):
        self.n = n
        self.students = []     # seats taken, ascending

    def seat(self):
        s = self.students
        if not s:
            p = 0
        else:
            best, p = -1, -1
            if s[0] > 0:
                best, p = s[0], 0
            for a, b in zip(s, s[1:]):
                dist = (b - a) // 2    # the middle seat, this far from the nearer student
                mid = a + dist
                if b - a >= 2 and dist > best:
                    best, p = dist, mid
            if s[-1] < self.n - 1 and self.n - 1 - s[-1] > best:
                p = self.n - 1
        bisect.insort(s, p)
        return p

    def leave(self, p):
        self.students.remove(p)

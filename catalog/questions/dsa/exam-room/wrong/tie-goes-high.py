import bisect


class ExamRoom:
    # Wrong on purpose: compares with >=, so on a tie the later (higher-numbered) seat wins.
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
                if b - a >= 2 and (b - a) // 2 >= best:
                    best, p = (b - a) // 2, a + (b - a) // 2
            if s[-1] < self.n - 1 and self.n - 1 - s[-1] >= best:
                p = self.n - 1
        bisect.insort(s, p)
        return p

    def leave(self, p):
        self.students.remove(p)

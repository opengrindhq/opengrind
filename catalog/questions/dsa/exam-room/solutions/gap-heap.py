import bisect
import heapq


class ExamRoom:
    def __init__(self, n):
        self.n = n
        self.students = []     # seats taken, ascending
        self.heap = []         # candidate gaps: (-distance, seat, (left, right))
        self.live = set()      # gaps still open, as (left, right)

    def seat(self):
        if not self.students:
            left, right, p = -1, self.n, 0
        else:
            while True:
                _, p, gap = heapq.heappop(self.heap)
                if gap in self.live:
                    break
            self.live.discard(gap)
            left, right = gap
        bisect.insort(self.students, p)
        self._offer(left, p)
        self._offer(p, right)
        return p

    def leave(self, p):
        i = bisect.bisect_left(self.students, p)
        left = self.students[i - 1] if i > 0 else -1
        right = self.students[i + 1] if i + 1 < len(self.students) else self.n
        del self.students[i]
        self.live.discard((left, p))
        self.live.discard((p, right))
        self._offer(left, right)

    def _offer(self, left, right):
        # The gap between two taken seats, or between a wall (-1 or n) and a taken seat.
        if left == -1 and right == self.n:
            return
        if left == -1:
            if right == 0:
                return
            seat, dist = 0, right
        elif right == self.n:
            if left == self.n - 1:
                return
            seat, dist = self.n - 1, self.n - 1 - left
        else:
            if right - left < 2:
                return
            dist = (right - left) // 2
            seat = left + dist
        gap = (left, right)
        self.live.add(gap)
        heapq.heappush(self.heap, (-dist, seat, gap))

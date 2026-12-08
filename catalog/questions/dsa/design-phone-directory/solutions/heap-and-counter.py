import heapq


class PhoneDirectory:
    def __init__(self, max_numbers):
        self.max_numbers = max_numbers
        self.taken = [False] * max_numbers
        self.fresh = 0  # numbers from here up have never been handed out
        self.freed = []  # min-heap of released numbers; all of them are below fresh

    def get(self):
        if self.freed:
            number = heapq.heappop(self.freed)
        elif self.fresh < self.max_numbers:
            number = self.fresh
            self.fresh += 1
        else:
            return -1
        self.taken[number] = True
        return number

    def check(self, number):
        return not self.taken[number]

    def release(self, number):
        if self.taken[number]:
            self.taken[number] = False
            heapq.heappush(self.freed, number)

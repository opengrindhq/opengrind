import heapq


class PhoneDirectory:
    def __init__(self, max_numbers):
        self.taken = [False] * max_numbers
        self.handed_out = [False] * max_numbers
        self.fresh = 0
        self.freed = []

    def get(self):
        if self.freed:
            number = heapq.heappop(self.freed)
        elif self.fresh < len(self.taken):
            number = self.fresh
            self.fresh += 1
        else:
            return -1
        self.taken[number] = True
        self.handed_out[number] = True
        return number

    def check(self, number):
        return not self.handed_out[number]

    def release(self, number):
        if self.taken[number]:
            self.taken[number] = False
            heapq.heappush(self.freed, number)

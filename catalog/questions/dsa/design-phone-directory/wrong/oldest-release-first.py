from collections import deque


class PhoneDirectory:
    def __init__(self, max_numbers):
        self.taken = [False] * max_numbers
        self.fresh = 0
        self.freed = deque()

    def get(self):
        if self.freed:
            number = self.freed.popleft()
        elif self.fresh < len(self.taken):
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
            self.freed.append(number)

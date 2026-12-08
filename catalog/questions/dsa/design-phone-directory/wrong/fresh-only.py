class PhoneDirectory:
    def __init__(self, max_numbers):
        self.max_numbers = max_numbers
        self.taken = [False] * max_numbers
        self.fresh = 0

    def get(self):
        if self.fresh < self.max_numbers:
            number = self.fresh
            self.fresh += 1
            self.taken[number] = True
            return number
        return -1

    def check(self, number):
        return not self.taken[number]

    def release(self, number):
        self.taken[number] = False

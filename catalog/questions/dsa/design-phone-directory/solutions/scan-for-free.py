class PhoneDirectory:
    def __init__(self, max_numbers):
        self.taken = [False] * max_numbers

    def get(self):
        for number, used in enumerate(self.taken):
            if not used:
                self.taken[number] = True
                return number
        return -1

    def check(self, number):
        return not self.taken[number]

    def release(self, number):
        self.taken[number] = False

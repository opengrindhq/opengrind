class DataStream:
    def __init__(self, value, k):
        self.value = value
        self.k = k
        self.run = 0  # how many numbers in a row, ending with the newest, equal value

    def consec(self, num):
        self.run = self.run + 1 if num == self.value else 0
        return self.run >= self.k

class DataStream:
    def __init__(self, value, k):
        self.value = value
        self.k = k
        self.stream = []

    def consec(self, num):
        self.stream.append(num)
        if len(self.stream) < self.k:
            return False
        return all(x == self.value for x in self.stream[-self.k:])

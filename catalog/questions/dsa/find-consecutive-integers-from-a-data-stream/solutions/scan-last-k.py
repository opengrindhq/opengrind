class DataStream:
    def __init__(self, value, k):
        self.value = value
        self.k = k
        self.stream = []

    def consec(self, num):
        self.stream.append(num)
        start = len(self.stream) - self.k  # where the last k numbers begin
        if start < 0:
            return False
        for i in range(start, len(self.stream)):
            if self.stream[i] != self.value:
                return False
        return True

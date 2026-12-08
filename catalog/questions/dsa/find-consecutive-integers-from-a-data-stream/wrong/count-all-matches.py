class DataStream:
    # Wrong on purpose: counts every match so far instead of a run of matches at the end.
    def __init__(self, value, k):
        self.value = value
        self.k = k
        self.matches = 0

    def consec(self, num):
        if num == self.value:
            self.matches += 1
        return self.matches >= self.k

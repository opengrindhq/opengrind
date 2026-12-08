class MinStack:
    # Wrong on purpose: copies of the minimum are not recorded, so the first pop of one removes the record.
    def __init__(self):
        self.values = []
        self.mins = []

    def push(self, val):
        self.values.append(val)
        if not self.mins or val < self.mins[-1]:
            self.mins.append(val)

    def pop(self):
        val = self.values.pop()
        if val == self.mins[-1]:
            self.mins.pop()

    def top(self):
        return self.values[-1]

    def get_min(self):
        return self.mins[-1]

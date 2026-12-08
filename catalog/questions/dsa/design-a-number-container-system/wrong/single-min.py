class NumberContainers:
    # Wrong on purpose: keeps only the smallest index for each number.
    def __init__(self):
        self.number_at = {}
        self.smallest = {}

    def change(self, index, number):
        old = self.number_at.get(index)
        if old is not None and self.smallest.get(old) == index:
            del self.smallest[old]
        self.number_at[index] = number
        if number not in self.smallest or index < self.smallest[number]:
            self.smallest[number] = index

    def find(self, number):
        return self.smallest.get(number, -1)

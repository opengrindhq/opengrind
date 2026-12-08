class NumberContainers:
    def __init__(self):
        self.number_at = {}  # index -> the number it holds now

    def change(self, index, number):
        self.number_at[index] = number

    def find(self, number):
        best = -1
        for index, held in self.number_at.items():
            if held == number and (best == -1 or index < best):
                best = index
        return best

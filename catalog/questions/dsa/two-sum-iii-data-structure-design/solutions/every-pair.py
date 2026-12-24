class TwoSum:
    def __init__(self):
        self.numbers = []

    def add(self, number):
        self.numbers.append(number)

    def find(self, value):
        n = len(self.numbers)
        for i in range(n):
            for j in range(i + 1, n):
                total = self.numbers[i] + self.numbers[j]
                if total == value:
                    return True
        return False

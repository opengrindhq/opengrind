VALUES = [20, 50, 100, 200, 500]


class ATM:
    def __init__(self):
        self.notes = [0, 0, 0, 0, 0]  # notes held of each value in VALUES

    def deposit(self, banknotes_count):
        for i in range(5):
            self.notes[i] += banknotes_count[i]

    def withdraw(self, amount):
        taken = [0, 0, 0, 0, 0]
        due = amount
        for i in range(4, -1, -1):
            value = VALUES[i]
            held = self.notes[i]
            fit = due // value  # how many notes of this value the amount still owed has room for
            use = min(held, fit)
            taken[i] = use
            due -= use * value
        if due > 0:
            return [-1]
        for j in range(5):
            self.notes[j] -= taken[j]
        return taken

VALUES = [20, 50, 100, 200, 500]


class ATM:
    def __init__(self):
        self.notes = [0, 0, 0, 0, 0]

    def deposit(self, banknotes_count):
        for i in range(5):
            self.notes[i] += banknotes_count[i]

    def withdraw(self, amount):
        # Wrong on purpose: takes notes out of the machine as it goes, and only then finds the amount unpaid.
        taken = [0, 0, 0, 0, 0]
        due = amount
        for i in range(4, -1, -1):
            use = min(self.notes[i], due // VALUES[i])
            taken[i] = use
            self.notes[i] -= use
            due -= use * VALUES[i]
        if due > 0:
            return [-1]
        return taken

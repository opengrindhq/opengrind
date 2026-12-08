class CashBox:
    """The notes in the machine, by value, and the largest-first plan that pays an amount from them."""

    def __init__(self):
        self.notes = {}

    def load(self, note, count):
        if note <= 0 or count <= 0:
            return False
        self.notes[note] = self.notes.get(note, 0) + count
        return True

    def total(self):
        return sum(note * count for note, count in self.notes.items())

    def plan(self, amount):
        plan, left = [], amount
        for note in sorted(self.notes, reverse=True):
            use = min(self.notes[note], left // note)
            if use > 0:
                plan.append([note, use])
                left -= use * note
        return plan if left == 0 else None

    def take(self, plan):
        for note, count in plan:
            self.notes[note] -= count
            if self.notes[note] == 0:
                del self.notes[note]

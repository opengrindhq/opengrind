class OrderedStream:
    # Wrong on purpose: returns everything that has gone out so far on every call, not only the new values.
    def __init__(self, n):
        self.slots = [None] * (n + 1)
        self.next_id = 1
        self.gone_out = []

    def insert(self, id_key, value):
        self.slots[id_key] = value
        while self.next_id < len(self.slots) and self.slots[self.next_id] is not None:
            self.gone_out.append(self.slots[self.next_id])
            self.next_id += 1
        return list(self.gone_out)

class OrderedStream:
    def __init__(self, n):
        self.n = n
        self.slots = [None] * (n + 1)  # slots[id] holds that id's value once it arrives
        self.next_id = 1  # the smallest id that has not gone out yet

    def insert(self, id_key, value):
        self.slots[id_key] = value
        ready = []
        while self.next_id <= self.n and self.slots[self.next_id] is not None:
            ready.append(self.slots[self.next_id])
            self.next_id += 1
        return ready

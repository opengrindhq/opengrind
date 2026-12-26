class OrderedStream:
    def __init__(self, n):
        self.n = n
        self.stored = {}
        self.returned = 0  # ids 1 through returned have already gone out

    def insert(self, id_key, value):
        self.stored[id_key] = value
        ready = []
        next_id = self.returned + 1
        # Sort every stored pair again on each insert, then walk the ids from the front.
        in_order = sorted(self.stored.items())
        for key, val in in_order:
            if key == next_id:
                ready.append(val)
                next_id += 1
            elif key > next_id:
                break
        self.returned = next_id - 1
        return ready

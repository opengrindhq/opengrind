class OrderedStream:
    def __init__(self, n):
        self.n = n
        self.stored = {}
        self.returned = 0  # ids 1 through returned have already been handed out

    def insert(self, id_key, value):
        self.stored[id_key] = value
        chunk = []
        expected = self.returned + 1
        # Sort every stored pair again on each insert, then walk the ids from the front.
        for key, val in sorted(self.stored.items()):
            if key == expected:
                chunk.append(val)
                expected += 1
            elif key > expected:
                break
        self.returned = expected - 1
        return chunk

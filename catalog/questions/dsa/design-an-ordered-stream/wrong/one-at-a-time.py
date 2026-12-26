class OrderedStream:
    # Wrong on purpose: hands out only the value for next_id, and never the run waiting behind it.
    def __init__(self, n):
        self.next_id = 1

    def insert(self, id_key, value):
        if id_key == self.next_id:
            self.next_id += 1
            return [value]
        return []

class OrderedStream:
    # Wrong on purpose: releases only the single value that is next, never the run queued behind it.
    def __init__(self, n):
        self.next_id = 1

    def insert(self, id_key, value):
        if id_key == self.next_id:
            self.next_id += 1
            return [value]
        return []

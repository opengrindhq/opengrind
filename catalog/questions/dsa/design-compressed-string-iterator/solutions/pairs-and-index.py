class StringIterator:
    def __init__(self, compressed_string):
        self.pairs = []  # [letter, copies left] for each run, in order
        i = 0
        n = len(compressed_string)
        while i < n:
            letter = compressed_string[i]
            i += 1
            start = i
            while i < n and compressed_string[i].isdigit():
                i += 1
            self.pairs.append([letter, int(compressed_string[start:i])])
        self.index = 0  # the run we are in

    def _skip_empty(self):
        while self.index < len(self.pairs) and self.pairs[self.index][1] == 0:
            self.index += 1

    def next(self):
        self._skip_empty()
        if self.index == len(self.pairs):
            return " "
        self.pairs[self.index][1] -= 1
        return self.pairs[self.index][0]

    def has_next(self):
        self._skip_empty()
        return self.index < len(self.pairs)

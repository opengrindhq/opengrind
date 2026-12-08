class StringIterator:
    def __init__(self, compressed_string):
        self.pairs = []
        i = 0
        n = len(compressed_string)
        while i < n:
            letter = compressed_string[i]
            i += 1
            start = i
            while i < n and compressed_string[i].isdigit():
                i += 1
            self.pairs.append([letter, int(compressed_string[start:i])])
        self.index = 0

    def next(self):
        while self.index < len(self.pairs) and self.pairs[self.index][1] == 0:
            self.index += 1
        if self.index == len(self.pairs):
            return " "
        self.pairs[self.index][1] -= 1
        return self.pairs[self.index][0]

    def has_next(self):
        return self.index < len(self.pairs)

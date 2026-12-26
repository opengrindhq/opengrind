class StringIterator:
    def __init__(self, compressed_string):
        self.runs = []
        i = 0
        n = len(compressed_string)
        while i < n:
            letter = compressed_string[i]
            i += 1
            start = i
            while i < n and compressed_string[i].isdigit():
                i += 1
            count = int(compressed_string[start:i])
            self.runs.append([letter, count])
        self.index = 0

    def next(self):
        while self.index < len(self.runs) and self.runs[self.index][1] == 0:
            self.index += 1
        if self.index == len(self.runs):
            return " "
        run = self.runs[self.index]
        run[1] -= 1
        return run[0]

    def has_next(self):
        return self.index < len(self.runs)

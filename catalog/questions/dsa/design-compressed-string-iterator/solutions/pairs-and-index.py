class StringIterator:
    def __init__(self, compressed_string):
        self.runs = []  # [letter, copies left] for each run, in order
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
        self.index = 0  # the current run

    def _pass_used_up(self):
        while self.index < len(self.runs) and self.runs[self.index][1] == 0:
            self.index += 1

    def next(self):
        self._pass_used_up()
        if self.index == len(self.runs):
            return " "
        run = self.runs[self.index]
        run[1] -= 1
        return run[0]

    def has_next(self):
        self._pass_used_up()
        return self.index < len(self.runs)

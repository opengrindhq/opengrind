class SplitIterator:
    def __init__(self, text: str, delimiter: str):
        self.text = text
        self.delimiter = delimiter
        self.pos = 0
        self.finished = False

    def has_next(self) -> bool:
        return not self.finished

    def next(self) -> str:
        end = self.text.find(self.delimiter, self.pos)
        if end == -1:
            self.finished = True
            return self.text[self.pos:]
        piece = self.text[self.pos:end]
        self.pos = end + 1
        return piece

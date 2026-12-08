class SplitIterator:
    # Wrong on purpose: has_next only checks whether the cursor is still inside the text.
    def __init__(self, text: str, delimiter: str):
        self.text = text
        self.delimiter = delimiter
        self.pos = 0

    def has_next(self) -> bool:
        return self.pos < len(self.text)

    def next(self) -> str:
        end = self.text.find(self.delimiter, self.pos)
        if end == -1:
            end = len(self.text)
        piece = self.text[self.pos:end]
        self.pos = end + 1
        return piece

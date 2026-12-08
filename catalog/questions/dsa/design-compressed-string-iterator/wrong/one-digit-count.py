class StringIterator:
    def __init__(self, compressed_string):
        parts = []
        i = 0
        while i < len(compressed_string):
            letter = compressed_string[i]
            count = 0
            if i + 1 < len(compressed_string) and compressed_string[i + 1].isdigit():
                count = int(compressed_string[i + 1])
            parts.append(letter * count)
            i += 2
        self.text = "".join(parts)
        self.pos = 0

    def next(self):
        if self.pos == len(self.text):
            return " "
        self.pos += 1
        return self.text[self.pos - 1]

    def has_next(self):
        return self.pos < len(self.text)

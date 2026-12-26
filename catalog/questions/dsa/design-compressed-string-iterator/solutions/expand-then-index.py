class StringIterator:
    def __init__(self, compressed_string):
        parts = []
        i = 0
        n = len(compressed_string)
        while i < n:
            letter = compressed_string[i]
            i += 1
            start = i
            while i < n and compressed_string[i].isdigit():
                i += 1
            count = int(compressed_string[start:i])
            parts.append(letter * count)
        self.text = "".join(parts)
        self.pos = 0

    def next(self):
        if self.pos == len(self.text):
            return " "
        self.pos += 1
        return self.text[self.pos - 1]

    def has_next(self):
        return self.pos < len(self.text)

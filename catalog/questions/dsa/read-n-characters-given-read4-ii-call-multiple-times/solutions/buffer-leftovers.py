class Solution:
    def __init__(self):
        self.chunk = []
        self.at = 0

    def read(self, buf, n):
        i = 0
        while i < n:
            if self.at == len(self.chunk):
                self.chunk = [""] * 4
                count = read4(self.chunk)
                self.chunk = self.chunk[:count]
                self.at = 0
                if count == 0:
                    break
            buf[i] = self.chunk[self.at]
            self.at += 1
            i += 1
        return i

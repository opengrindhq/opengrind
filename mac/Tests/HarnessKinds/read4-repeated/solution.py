class Solution:
    def __init__(self):
        self.left = []

    def read(self, buf, n):
        i = 0
        while i < n:
            if not self.left:
                chunk = [""] * 4
                count = read4(chunk)
                if count == 0:
                    break
                self.left = chunk[:count]
            buf[i] = self.left.pop(0)
            i += 1
        return i

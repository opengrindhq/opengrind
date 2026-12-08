class Disk:
    """The bytes that survive a crash."""

    def __init__(self):
        self.data = ""

    def write(self, text):
        self.data += text

    def read(self):
        return self.data

    def truncate(self, size):
        self.data = self.data[:size]

    def damage(self, index):
        if index < 0 or index >= len(self.data):
            return False
        mark = "Y" if self.data[index] == "X" else "X"
        self.data = self.data[:index] + mark + self.data[index + 1:]
        return True

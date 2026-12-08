class TextEditor:
    def __init__(self):
        self.left = []
        self.right = []

    def add_text(self, text):
        self.left.extend(text)

    def delete_text(self, k):
        count = min(k, len(self.left))
        del self.left[len(self.left) - count:]
        return count

    def cursor_left(self, k):
        for _ in range(min(k, len(self.left))):
            self.right.append(self.left.pop())
        return "".join(self.left)

    def cursor_right(self, k):
        for _ in range(min(k, len(self.right))):
            self.left.append(self.right.pop())
        return "".join(self.left)

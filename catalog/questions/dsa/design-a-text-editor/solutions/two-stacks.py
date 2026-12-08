class TextEditor:
    def __init__(self):
        self.left = []   # letters before the cursor, nearest last
        self.right = []  # letters after the cursor, nearest last

    def add_text(self, text):
        self.left.extend(text)

    def delete_text(self, k):
        count = min(k, len(self.left))
        del self.left[len(self.left) - count:]
        return count

    def cursor_left(self, k):
        for _ in range(min(k, len(self.left))):
            self.right.append(self.left.pop())
        return self.recent()

    def cursor_right(self, k):
        for _ in range(min(k, len(self.right))):
            self.left.append(self.right.pop())
        return self.recent()

    def recent(self):
        return "".join(self.left[-10:])

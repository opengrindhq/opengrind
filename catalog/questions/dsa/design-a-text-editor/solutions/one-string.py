class TextEditor:
    def __init__(self):
        self.text = ""
        self.cursor = 0  # how many letters are before the cursor

    def add_text(self, text):
        before = self.text[:self.cursor]
        after = self.text[self.cursor:]
        self.text = before + text + after
        end = self.cursor + len(text)  # where the new letters stop
        self.cursor = end

    def delete_text(self, k):
        count = min(k, self.cursor)
        before = self.text[:self.cursor - count]
        after = self.text[self.cursor:]
        self.text = before + after
        self.cursor -= count
        return count

    def cursor_left(self, k):
        self.cursor = max(0, self.cursor - k)
        return self.recent()

    def cursor_right(self, k):
        self.cursor = min(len(self.text), self.cursor + k)
        return self.recent()

    def recent(self):
        return self.text[max(0, self.cursor - 10):self.cursor]

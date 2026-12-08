from whole import WholeNumber


class TextField:
    """Plain characters, one position for each character."""

    def __init__(self, text=""):
        self.text = text

    def size(self):
        return len(self.text)

    def read(self, position, count):
        if position < 0 or position >= len(self.text) or count <= 0:
            return ""
        return self.text[position:position + count]

    def write(self, position, data):
        if position < 0 or position > len(self.text):
            return False
        self.text = self.text[:position] + data + self.text[position + len(data):]
        return True

    def increment(self, delta):
        return -1

    def copy(self):
        return TextField(self.text)


class CounterField:
    """One whole number from 0 up to the limit, at position 0."""

    LIMIT = 1000000000000000

    def __init__(self, value=0):
        self.value = value

    def size(self):
        return 1

    def read(self, position, count):
        if position != 0 or count <= 0:
            return ""
        return str(self.value)

    def write(self, position, data):
        if position != 0:
            return False
        parsed = WholeNumber.parse(data, False)
        if parsed is None:
            return False
        self.value = parsed
        return True

    def increment(self, delta):
        if delta < -self.LIMIT or delta > self.LIMIT:
            return -1
        following = self.value + delta
        if following < 0 or following > self.LIMIT:
            return -1
        self.value = following
        return following

    def copy(self):
        return CounterField(self.value)


class ListField:
    """Items in order, one position for each item."""

    def __init__(self, items=None):
        self.items = [] if items is None else items

    def size(self):
        return len(self.items)

    def read(self, position, count):
        if position < 0 or position >= len(self.items) or count <= 0:
            return ""
        return ",".join(self.items[position:position + count])

    def write(self, position, data):
        if position < 0 or position > len(self.items):
            return False
        if position == len(self.items):
            self.items.append(data)
        else:
            self.items[position] = data
        return True

    def increment(self, delta):
        return -1

    def copy(self):
        return ListField(list(self.items))

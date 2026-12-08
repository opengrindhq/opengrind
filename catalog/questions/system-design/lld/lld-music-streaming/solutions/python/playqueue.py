class PlayQueue:
    """A list of song ids and the place in it that is playing now."""

    def __init__(self):
        self.items = []
        self.position = -1

    def add(self, song):
        self.items.append(song)

    def size(self):
        return len(self.items)

    def current(self):
        return None if self.position < 0 else self.items[self.position]

    def move_to(self, index):
        self.position = index

    def upcoming(self):
        return list(self.items[self.position + 1:])

    def move(self, from_pos, to_pos):
        count = len(self.items) - self.position - 1
        if from_pos < 0 or from_pos >= count or to_pos < 0 or to_pos >= count:
            return False
        base = self.position + 1
        song = self.items.pop(base + from_pos)
        self.items.insert(base + to_pos, song)
        return True

    def remove_upcoming(self, pos):
        count = len(self.items) - self.position - 1
        if pos < 0 or pos >= count:
            return False
        self.items.pop(self.position + 1 + pos)
        return True

    def replace_upcoming(self, songs):
        self.items[self.position + 1:] = list(songs)


class History:
    """Every song that has started, oldest first."""

    def __init__(self):
        self.plays = []

    def record(self, song):
        self.plays.append(song)

    def entries(self):
        return list(self.plays)

class ListSource:
    """A list of songs kept in the order they were added."""

    def __init__(self):
        self.items = []
        self.ids = set()

    def add(self, song):
        if song.id == "" or song.id in self.ids:
            return False
        self.ids.add(song.id)
        self.items.append(song)
        return True

    def songs(self):
        return self.items


class Cursor:
    """Reads one source from the front, for one playlist only."""

    def __init__(self, source):
        self.songs = source.songs()
        self.position = 0

    def take(self, rule, used):
        """The next song the rule allows that is not used yet, or None. Songs passed over are gone for this playlist."""
        while self.position < len(self.songs):
            song = self.songs[self.position]
            self.position += 1
            if rule.allows(song) and song.id not in used:
                return song
        return None

from modes import Linear, RepeatAll, RepeatOne
from playqueue import History, PlayQueue
from shuffler import Shuffler


class Player:
    """What is queued, what has played, and how playback moves on."""

    def __init__(self, library):
        self.library = library
        self.queue = PlayQueue()
        self.log = History()
        self.shuffler = Shuffler()
        off = Linear()
        self.modes = {"off": off, "one": RepeatOne(off), "all": RepeatAll()}
        self.mode = off

    def enqueue(self, song):
        if not self.library.has_song(song):
            return False
        self.queue.add(song)
        return True

    def enqueue_playlist(self, name):
        songs = self.library.playlist(name)
        for song in songs:
            self.queue.add(song)
        return len(songs)

    def play_next(self):
        return self._play(False)

    def song_finished(self):
        return self._play(True)

    def _play(self, ended):
        index = self.mode.next(self.queue.position, self.queue.size(), ended)
        if index < 0:
            return None
        self.queue.move_to(index)
        song = self.queue.current()
        self.log.record(song)
        return song

    def current(self):
        return self.queue.current()

    def upcoming(self):
        return self.queue.upcoming()

    def history(self):
        return self.log.entries()

    def move(self, from_pos, to_pos):
        return self.queue.move(from_pos, to_pos)

    def remove_upcoming(self, pos):
        return self.queue.remove_upcoming(pos)

    def shuffle_upcoming(self, seed):
        if seed < 0:
            return False
        self.queue.replace_upcoming(self.shuffler.shuffle(self.queue.upcoming(), seed))
        return True

    def set_repeat(self, name):
        mode = self.modes.get(name)
        if mode is None:
            return False
        self.mode = mode
        return True

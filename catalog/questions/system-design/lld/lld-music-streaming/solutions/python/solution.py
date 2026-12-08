from library import Library
from player import Player


class MusicPlayer:
    """The class the tests call. It only passes calls along and turns nothing into each method's answer."""

    def __init__(self):
        self.library = Library()
        self.player = Player(self.library)

    def add_song(self, song, artist, album):
        return self.library.add_song(song, artist, album)

    def enqueue(self, song):
        return self.player.enqueue(song)

    def play_next(self):
        return self._or_empty(self.player.play_next())

    def current(self):
        return self._or_empty(self.player.current())

    def upcoming(self):
        return self.player.upcoming()

    def history(self):
        return self.player.history()

    def album_songs(self, album):
        return self.library.album_songs(album)

    def artist_songs(self, artist):
        return self.library.artist_songs(artist)

    def create_playlist(self, name):
        return self.library.create_playlist(name)

    def add_to_playlist(self, name, song):
        return self.library.add_to_playlist(name, song)

    def playlist(self, name):
        return self.library.playlist(name)

    def enqueue_playlist(self, name):
        return self.player.enqueue_playlist(name)

    def remove_song(self, song):
        return self.library.remove_song(song)

    def move_upcoming(self, from_pos, to_pos):
        return self.player.move(from_pos, to_pos)

    def remove_upcoming(self, pos):
        return self.player.remove_upcoming(pos)

    def shuffle_upcoming(self, seed):
        return self.player.shuffle_upcoming(seed)

    def set_repeat(self, mode):
        return self.player.set_repeat(mode)

    def song_finished(self):
        return self._or_empty(self.player.song_finished())

    @staticmethod
    def _or_empty(song):
        return "" if song is None else song

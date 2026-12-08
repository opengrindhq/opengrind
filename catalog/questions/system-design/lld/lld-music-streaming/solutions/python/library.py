from models import Song


class Catalog:
    """The songs on offer, kept in the order they were added."""

    def __init__(self):
        self.songs = {}

    def add(self, song_id, artist, album):
        if not song_id or not artist or not album or song_id in self.songs:
            return False
        self.songs[song_id] = Song(song_id, artist, album)
        return True

    def has(self, song_id):
        return song_id in self.songs

    def remove(self, song_id):
        return self.songs.pop(song_id, None) is not None

    def in_album(self, album):
        return [s.id for s in self.songs.values() if s.album == album]

    def by_artist(self, artist):
        return [s.id for s in self.songs.values() if s.artist == artist]


class Playlists:
    """Named lists of song ids, each in the order songs were added."""

    def __init__(self):
        self.lists = {}

    def create(self, name):
        if not name or name in self.lists:
            return False
        self.lists[name] = []
        return True

    def add(self, name, song_id):
        songs = self.lists.get(name)
        if songs is None or song_id in songs:
            return False
        songs.append(song_id)
        return True

    def songs(self, name):
        return list(self.lists.get(name, []))

    def forget(self, song_id):
        for songs in self.lists.values():
            if song_id in songs:
                songs.remove(song_id)


class Library:
    """The catalog and the playlists, kept in step when a song is removed."""

    def __init__(self):
        self.catalog = Catalog()
        self.playlists = Playlists()

    def add_song(self, song, artist, album):
        return self.catalog.add(song, artist, album)

    def has_song(self, song):
        return self.catalog.has(song)

    def album_songs(self, album):
        return self.catalog.in_album(album)

    def artist_songs(self, artist):
        return self.catalog.by_artist(artist)

    def create_playlist(self, name):
        return self.playlists.create(name)

    def add_to_playlist(self, name, song):
        return self.catalog.has(song) and self.playlists.add(name, song)

    def playlist(self, name):
        return self.playlists.songs(name)

    def remove_song(self, song):
        if not self.catalog.remove(song):
            return False
        self.playlists.forget(song)
        return True

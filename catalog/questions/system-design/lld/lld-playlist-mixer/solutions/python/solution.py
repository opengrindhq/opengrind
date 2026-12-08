from studio import Studio


class PlaylistMixer:
    """The class the tests call. It only passes calls along to the studio."""

    def __init__(self):
        self.studio = Studio()

    def add_song(self, source, song, genre, language):
        return self.studio.add_song(source, song, genre, language)

    def build(self, count):
        return self.studio.playlist(count)

    def set_mix(self, curated_parts, recommended_parts):
        return self.studio.set_mix(curated_parts, recommended_parts)

    def block_genre(self, user, genre):
        return self.studio.block_genre(user, genre)

    def block_language(self, user, language):
        return self.studio.block_language(user, language)

    def build_for(self, user, count):
        return self.studio.playlist_for(user, count)

    def mute_song(self, user, song):
        return self.studio.mute_song(user, song)

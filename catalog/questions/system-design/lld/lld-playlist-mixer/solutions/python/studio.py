from filters import AllowAll, Profile
from mixing import Mixer, Ratio
from models import Song
from sources import ListSource


class Studio:
    """Owns the two song lists, the proportion and every user's profile."""

    def __init__(self):
        self.sources = {"curated": ListSource(), "recommended": ListSource()}
        self.profiles = {}
        self.mixer = Mixer()
        self.everyone = AllowAll()
        self.ratio = Ratio(1, 1)

    def add_song(self, source, song, genre, language):
        target = self.sources.get(source)
        return target is not None and target.add(Song(song, genre, language))

    def set_mix(self, curated, recommended):
        if not (1 <= curated <= 100 and 1 <= recommended <= 100):
            return False
        self.ratio = Ratio(curated, recommended)
        return True

    def playlist(self, count):
        return self._mix(self.everyone, count)

    def playlist_for(self, user, count):
        if user == "":
            return []
        profile = self.profiles.get(user)
        return self._mix(self.everyone if profile is None else profile.filter, count)

    def block_genre(self, user, genre):
        return user != "" and self._profile_of(user).genres.add(genre)

    def block_language(self, user, language):
        return user != "" and self._profile_of(user).languages.add(language)

    def mute_song(self, user, song):
        return user != "" and self._profile_of(user).muted.add(song)

    def _profile_of(self, user):
        return self.profiles.setdefault(user, Profile())

    def _mix(self, rule, count):
        return self.mixer.mix(self.sources["curated"], self.sources["recommended"], self.ratio, rule, count)

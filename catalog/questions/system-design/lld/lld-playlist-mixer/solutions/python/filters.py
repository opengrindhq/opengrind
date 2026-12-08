class AllowAll:
    """The rule that refuses nothing."""

    def allows(self, song):
        return True


class Blocklist:
    """Refuses songs whose trait, such as genre or id, is on the list."""

    def __init__(self, trait):
        self.trait = trait
        self.blocked = set()

    def add(self, value):
        if value == "" or value in self.blocked:
            return False
        self.blocked.add(value)
        return True

    def allows(self, song):
        return self.trait(song) not in self.blocked


class FilterChain:
    """Allows a song only if every rule in the chain does."""

    def __init__(self, filters):
        self.filters = filters

    def allows(self, song):
        return all(rule.allows(song) for rule in self.filters)


class Profile:
    """What one user does not want to hear, as three lists and the chain made of them."""

    def __init__(self):
        self.genres = Blocklist(lambda song: song.genre)
        self.languages = Blocklist(lambda song: song.language)
        self.muted = Blocklist(lambda song: song.id)
        self.filter = FilterChain([self.genres, self.languages, self.muted])

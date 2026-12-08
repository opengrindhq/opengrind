class PathText:
    """Splits a dotted path into keys and joins a key onto a path."""

    @staticmethod
    def split(path):
        """The keys of a path, or None if the path is not valid."""
        keys = path.split('.')
        for key in keys:
            if not key or '"' in key or chr(92) in key:
                return None
        return keys

    @staticmethod
    def join(path, key):
        return key if not path else path + '.' + key

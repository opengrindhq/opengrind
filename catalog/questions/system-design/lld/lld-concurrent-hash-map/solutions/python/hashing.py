class Hashing:
    """The one hash function, the same in both languages, so tests agree on where a key goes."""

    @staticmethod
    def of(key):
        hash_value = 0
        for ch in key:
            hash_value = (hash_value * 31 + ord(ch)) & 0x7FFFFFFF
        return hash_value

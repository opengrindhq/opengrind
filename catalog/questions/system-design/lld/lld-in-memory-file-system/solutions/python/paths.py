class Path:
    """A path cut into its parts, with empty parts, dots and double dots already resolved."""

    def __init__(self, parts):
        self.parts = parts

    @staticmethod
    def parse(text):
        """The path, or None if the text is not a valid path."""
        if not text.startswith("/"):
            return None
        parts = []
        for part in text.split("/"):
            if part == "" or part == ".":
                continue
            if part == "..":
                if parts:
                    parts.pop()
            else:
                parts.append(part)
        return Path(parts)

    def is_root(self):
        return not self.parts

    def name(self):
        return self.parts[-1] if self.parts else ""

    def parent(self):
        return Path(self.parts[:-1])

    def within(self, other):
        return self.parts[:len(other.parts)] == other.parts

    def text(self):
        return "/" + "/".join(self.parts)

class Text:
    """A short piece of text, shown as it is."""

    def valid(self, content):
        return 1 <= len(content) <= 30

    def describe(self, content):
        return content


class Photo:
    """A file name, shown with a photo tag."""

    def valid(self, content):
        return len(content) > 4 and " " not in content and content.endswith((".jpg", ".png"))

    def describe(self, content):
        return "[photo] " + content


class Link:
    """A target without spaces that contains a slash, shown with a link tag."""

    def valid(self, content):
        return len(content) > 0 and " " not in content and "/" in content

    def describe(self, content):
        return "[link] " + content


KINDS = {"text": Text(), "photo": Photo(), "link": Link()}

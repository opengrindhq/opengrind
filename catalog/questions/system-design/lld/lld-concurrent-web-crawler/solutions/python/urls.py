MARK = "//"


class UrlRules:
    """Turns any spelling of a URL into one plain form, and reads its host and path."""

    @staticmethod
    def normalize(text):
        """The plain form of the URL, or the empty string if it is not well-formed."""
        if text is None or text == "" or any(ord(ch) <= 32 for ch in text):
            return ""
        if not text.startswith(MARK):
            return ""
        rest = text[len(MARK):]
        cut = rest.find("#")
        if cut >= 0:
            rest = rest[:cut]
        end = len(rest)
        for i, ch in enumerate(rest):
            if ch == "/" or ch == "?":
                end = i
                break
        authority = rest[:end].lower()
        tail = rest[end:]
        colon = authority.find(":")
        host = authority if colon < 0 else authority[:colon]
        if host == "":
            return ""
        if colon >= 0:
            port = authority[colon + 1:]
            if port == "" or any(ch < "0" or ch > "9" for ch in port):
                return ""
        query_at = tail.find("?")
        path = tail if query_at < 0 else tail[:query_at]
        query = "" if query_at < 0 else tail[query_at:]
        while len(path) > 1 and path.endswith("/"):
            path = path[:-1]
        if path == "":
            path = "/"
        if query == "?":
            query = ""
        return MARK + authority + path + query

    @staticmethod
    def host(url):
        """The host of a plain URL, without its port."""
        if url == "":
            return ""
        rest = url[len(MARK):]
        authority = rest[:rest.find("/")]
        colon = authority.find(":")
        return authority if colon < 0 else authority[:colon]

    @staticmethod
    def path(url):
        """The path of a plain URL, without its query."""
        rest = url[len(MARK):]
        tail = rest[rest.find("/"):]
        query_at = tail.find("?")
        return tail if query_at < 0 else tail[:query_at]

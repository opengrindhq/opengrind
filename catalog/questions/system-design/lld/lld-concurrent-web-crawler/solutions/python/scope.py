from urls import UrlRules


class Scope:
    """Says whether a plain URL belongs to the crawl: the start's host, and not under an excluded path."""

    def __init__(self, host):
        self.host = host
        self.excluded = []

    def allows(self, url):
        if UrlRules.host(url) != self.host:
            return False
        path = UrlRules.path(url)
        return not any(path.startswith(prefix) for prefix in self.excluded)

    def exclude(self, prefix):
        if prefix.startswith("/") and prefix not in self.excluded:
            self.excluded.append(prefix)

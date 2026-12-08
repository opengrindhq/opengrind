from urls import UrlRules


class FakeFetcher:
    """The made-up site: the links on each page, and how often each page was fetched. Python leaves the Fetcher interface to duck typing."""

    def __init__(self):
        self.pages = {}
        self.fetches = {}

    def add_page(self, url, links):
        key = UrlRules.normalize(url)
        if key != "":
            self.pages[key] = list(links)

    def fetch(self, url):
        self.fetches[url] = self.fetches.get(url, 0) + 1
        return list(self.pages.get(url, []))

    def count(self, url):
        return self.fetches.get(UrlRules.normalize(url), 0)

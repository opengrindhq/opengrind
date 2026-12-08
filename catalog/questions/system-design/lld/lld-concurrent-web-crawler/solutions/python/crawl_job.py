from frontier import Frontier
from scope import Scope
from urls import UrlRules


class CrawlJob:
    """Runs the crawl: hands pages to workers, fetches outside the lock, and claims the new links."""

    def __init__(self, start_url, threads, fetcher):
        self.fetcher = fetcher
        self.threads = max(1, threads)
        self.frontier = Frontier()
        self.start = UrlRules.normalize(start_url)
        self.scope = Scope(UrlRules.host(self.start))
        if self.start != "":
            self.frontier.claim(self.start)

    def next_url(self, worker):
        if worker < 1 or worker > self.threads:
            return ""
        return self.frontier.take(worker)

    def finish(self, worker):
        """Fetches the worker's page, claims its new links, and returns how many were queued."""
        if worker < 1 or worker > self.threads:
            return -1
        url = self.frontier.current(worker)
        if url == "":
            return -1
        added = 0
        for link in self.fetcher.fetch(url):
            page = UrlRules.normalize(link)
            if page != "" and self.scope.allows(page) and self.frontier.claim(page):
                added += 1
        self.frontier.release(worker)
        return added

    def run(self):
        """Lets every worker take turns until no page is queued or being fetched, then lists the pages, sorted."""
        while self.frontier.pending() > 0:
            for worker in range(1, self.threads + 1):
                if self.frontier.busy(worker):
                    self.finish(worker)
            for worker in range(1, self.threads + 1):
                self.next_url(worker)
        return self.frontier.visited_sorted()

    def pending(self):
        return self.frontier.pending()

    def exclude(self, prefix):
        self.scope.exclude(prefix)

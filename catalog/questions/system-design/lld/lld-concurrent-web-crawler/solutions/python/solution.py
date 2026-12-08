from crawl_job import CrawlJob
from fetcher import FakeFetcher
from urls import UrlRules


class WebCrawler:
    """The class the tests call. It only passes calls along."""

    def __init__(self, start_url, threads):
        self.fetcher = FakeFetcher()
        self.job = CrawlJob(start_url, threads, self.fetcher)

    def add_page(self, url, links):
        self.fetcher.add_page(url, links)

    def crawl(self):
        return self.job.run()

    def fetch_count(self, url):
        return self.fetcher.count(url)

    def normalize(self, url):
        return UrlRules.normalize(url)

    def next_url(self, worker):
        return self.job.next_url(worker)

    def finish(self, worker):
        return self.job.finish(worker)

    def pending(self):
        return self.job.pending()

    def exclude(self, prefix):
        self.job.exclude(prefix)


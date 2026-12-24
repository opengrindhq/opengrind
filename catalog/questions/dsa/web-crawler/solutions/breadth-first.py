def crawl(start_url, parser):
    def host_of(url):
        return url[len("http://"):].split("/")[0]

    host = host_of(start_url)
    seen = {start_url}
    queue = [start_url]
    for url in queue:  # the list grows while we read it
        for link in parser.get_urls(url):
            if link not in seen and host_of(link) == host:
                seen.add(link)
                queue.append(link)
    return queue

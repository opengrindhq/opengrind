def crawl(start_url, parser):
    host = start_url[len("http://"):].split("/")[0]
    seen = {start_url}
    queue = [start_url]
    for url in queue:
        for link in parser.get_urls(url):
            if link in seen or link[len("http://"):].split("/")[0] != host:
                continue
            seen.add(link)
            queue.append(link)
    return queue

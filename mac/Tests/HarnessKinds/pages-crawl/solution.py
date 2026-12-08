def crawl(start_url, parser):
    seen = {start_url}
    queue = [start_url]
    for url in queue:
        for link in parser.get_urls(url):
            if link not in seen:
                seen.add(link)
                queue.append(link)
    return sorted(seen)

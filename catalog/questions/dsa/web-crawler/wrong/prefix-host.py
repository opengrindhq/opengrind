def crawl(start_url, parser):
    # Follows any link whose host text starts with the start host's text.
    start_host = start_url[len("http://"):].split("/")[0]
    seen = {start_url}
    queue = [start_url]
    for url in queue:
        for link in parser.get_urls(url):
            if link not in seen and link[len("http://"):].startswith(start_host):
                seen.add(link)
                queue.append(link)
    return queue

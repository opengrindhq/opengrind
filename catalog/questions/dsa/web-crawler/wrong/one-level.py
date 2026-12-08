def crawl(start_url, parser):
    # Lists the start page and its direct links on the same host, and reads nothing further.
    host = start_url[len("http://"):].split("/")[0]
    found = [start_url]
    for link in parser.get_urls(start_url):
        if link not in found and link[len("http://"):].split("/")[0] == host:
            found.append(link)
    return found

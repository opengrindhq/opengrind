function crawl(startUrl, parser) {
    const hostOf = (url) => url.slice('http://'.length).split('/')[0];
    const host = hostOf(startUrl);
    const seen = new Set([startUrl]);
    const queue = [startUrl];
    for (const url of queue) {
        for (const link of parser.getUrls(url)) {
            if (!seen.has(link) && hostOf(link) === host) {
                seen.add(link);
                queue.push(link);
            }
        }
    }
    return queue;
}

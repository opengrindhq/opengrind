function crawl(startUrl, parser) {
    const seen = new Set([startUrl]);
    const queue = [startUrl];
    for (const url of queue) {
        for (const link of parser.getUrls(url)) {
            if (!seen.has(link)) {
                seen.add(link);
                queue.push(link);
            }
        }
    }
    return [...seen].sort();
}

class Solution {
    public List<String> crawl(String startUrl, HtmlParser parser) {
        String host = hostOf(startUrl);
        Set<String> seen = new HashSet<>();
        seen.add(startUrl);
        List<String> queue = new ArrayList<>();
        queue.add(startUrl);
        for (int i = 0; i < queue.size(); i++) {
            for (String link : parser.getUrls(queue.get(i))) {
                if (!seen.contains(link) && hostOf(link).equals(host)) {
                    seen.add(link);
                    queue.add(link);
                }
            }
        }
        return queue;
    }

    private String hostOf(String url) {
        return url.substring("http://".length()).split("/")[0];
    }
}

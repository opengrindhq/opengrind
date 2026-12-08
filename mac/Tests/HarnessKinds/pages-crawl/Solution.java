class Solution {
    public List<String> crawl(String startUrl, HtmlParser parser) {
        Set<String> seen = new TreeSet<>(List.of(startUrl));
        List<String> queue = new ArrayList<>(List.of(startUrl));
        for (int i = 0; i < queue.size(); i++) {
            for (String link : parser.getUrls(queue.get(i))) {
                if (seen.add(link)) queue.add(link);
            }
        }
        return new ArrayList<>(seen);
    }
}

class BrowserHistory {
    private List<String> pages = new ArrayList<>();
    private int pos = 0;

    public BrowserHistory(String homepage) {
        pages.add(homepage);
    }

    public void visit(String url) {
        // Copy the pages up to the current one, then add the new page after them.
        List<String> kept = new ArrayList<>(pages.subList(0, pos + 1));
        kept.add(url);
        pages = kept;
        pos++;
    }

    public String back(int steps) {
        pos = Math.max(0, pos - steps);
        return pages.get(pos);
    }

    public String forward(int steps) {
        pos = Math.min(pages.size() - 1, pos + steps);
        return pages.get(pos);
    }
}

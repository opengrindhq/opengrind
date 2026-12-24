class BrowserHistory {
    private String current;
    // The nearest page is on top of each stack.
    private final Stack<String> behind = new Stack<>();
    private Stack<String> ahead = new Stack<>();

    public BrowserHistory(String homepage) {
        current = homepage;
    }

    public void visit(String url) {
        behind.push(current);
        current = url;
        ahead = new Stack<>();
    }

    public String back(int steps) {
        int moves = Math.min(steps, behind.size());
        for (int i = 0; i < moves; i++) {
            ahead.push(current);
            current = behind.pop();
        }
        return current;
    }

    public String forward(int steps) {
        int moves = Math.min(steps, ahead.size());
        for (int i = 0; i < moves; i++) {
            behind.push(current);
            current = ahead.pop();
        }
        return current;
    }
}

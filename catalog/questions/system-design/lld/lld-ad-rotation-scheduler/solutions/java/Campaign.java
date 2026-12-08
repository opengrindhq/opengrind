class Campaign {
    final String name;
    final int quota;
    final int weight;
    int shown = 0;
    Window window = null;

    Campaign(String name, int quota, int weight) {
        this.name = name;
        this.quota = quota;
        this.weight = weight;
    }

    boolean canShow(long now) {
        return shown < quota && (window == null || window.contains(now));
    }

    void show() {
        shown++;
    }
}

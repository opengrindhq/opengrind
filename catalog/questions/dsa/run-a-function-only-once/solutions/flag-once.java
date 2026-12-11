class OnceWrapper {
    private boolean ran = false;

    public OnceWrapper() {
    }

    public int[] call(int[] args) {
        if (ran) return new int[0];
        ran = true;
        int total = 0;
        for (int x : args) total += x;
        return new int[] {total};
    }
}

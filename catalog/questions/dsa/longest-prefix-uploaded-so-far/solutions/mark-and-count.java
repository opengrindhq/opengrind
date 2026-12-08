class UploadPrefix {
    private final int n;
    private int prefix;  // the answer so far; it never goes back
    private final boolean[] uploaded;

    public UploadPrefix(int n) {
        this.n = n;
        this.uploaded = new boolean[n + 2];
    }

    public void upload(int video) {
        uploaded[video] = true;
    }

    public int longest() {
        // Only the video just past the prefix can extend it, and each video is passed once.
        while (prefix < n && uploaded[prefix + 1]) prefix++;
        return prefix;
    }
}

/** Matches files whose size is within the range, both ends included. */
class SizeBetween implements Criterion {
    private final long least;
    private final long most;

    SizeBetween(long least, long most) {
        this.least = least;
        this.most = most;
    }

    @Override
    public boolean matches(FileEntry file) {
        return file.size >= least && file.size <= most;
    }
}

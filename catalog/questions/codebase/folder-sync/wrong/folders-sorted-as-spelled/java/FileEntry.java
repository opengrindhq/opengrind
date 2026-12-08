/** One file of a snapshot, as its line gives it. */
final class FileEntry {
    /** As the snapshot spells it. */
    final String path;
    /** Bytes. */
    final long size;
    /** Seconds since 1970. */
    final long mtime;
    /** Look at it through a FingerprintReader, which counts what it reads. */
    final String fingerprint;
    /** What the file is found by: its folded path. */
    final String key;

    FileEntry(String path, long size, long mtime, String fingerprint) {
        this.path = path;
        this.size = size;
        this.mtime = mtime;
        this.fingerprint = fingerprint;
        this.key = PathNames.fold(path);
    }

    @Override
    public String toString() {
        return path + " " + size + " " + mtime + " " + fingerprint;
    }
}

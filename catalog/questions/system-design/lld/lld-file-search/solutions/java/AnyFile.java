/** Matches every file. */
class AnyFile implements Criterion {
    @Override
    public boolean matches(FileEntry file) {
        return true;
    }
}

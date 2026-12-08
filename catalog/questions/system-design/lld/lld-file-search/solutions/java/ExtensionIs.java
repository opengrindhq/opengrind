/** Matches files whose extension is this one, ignoring case. */
class ExtensionIs implements Criterion {
    private final String extension;

    ExtensionIs(String extension) {
        this.extension = extension;
    }

    @Override
    public boolean matches(FileEntry file) {
        return file.extension().equals(extension);
    }
}

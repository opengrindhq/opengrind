/** One question about one file: does it match? */
interface Criterion {
    boolean matches(FileEntry file);
}

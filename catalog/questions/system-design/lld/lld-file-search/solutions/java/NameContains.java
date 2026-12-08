import java.util.Locale;

/** Matches files whose own name contains this text, ignoring case. */
class NameContains implements Criterion {
    private final String text;

    NameContains(String text) {
        this.text = text;
    }

    @Override
    public boolean matches(FileEntry file) {
        return file.name.toLowerCase(Locale.ROOT).contains(text);
    }
}

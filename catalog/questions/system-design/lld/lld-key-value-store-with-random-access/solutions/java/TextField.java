/** Plain characters, one position for each character. */
class TextField implements Field {
    private String text;

    TextField() {
        this("");
    }

    private TextField(String text) {
        this.text = text;
    }

    @Override
    public long size() {
        return text.length();
    }

    @Override
    public String read(long position, long count) {
        if (position < 0 || position >= text.length() || count <= 0) {
            return "";
        }
        int end = count >= text.length() - position ? text.length() : (int) (position + count);
        return text.substring((int) position, end);
    }

    @Override
    public boolean write(long position, String data) {
        if (position < 0 || position > text.length()) {
            return false;
        }
        int start = (int) position;
        int end = Math.min(text.length(), start + data.length());
        text = text.substring(0, start) + data + text.substring(end);
        return true;
    }

    @Override
    public long increment(long delta) {
        return -1;
    }

    @Override
    public Field copy() {
        return new TextField(text);
    }
}

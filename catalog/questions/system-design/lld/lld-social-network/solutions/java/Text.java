/** A short piece of text, shown as it is. */
class Text implements PostKind {
    @Override
    public boolean valid(String content) {
        return content.length() >= 1 && content.length() <= 30;
    }

    @Override
    public String describe(String content) {
        return content;
    }
}

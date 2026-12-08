/** A target without spaces that contains a slash, shown with a link tag. */
class Link implements PostKind {
    @Override
    public boolean valid(String content) {
        return content.length() > 0 && !content.contains(" ") && content.contains("/");
    }

    @Override
    public String describe(String content) {
        return "[link] " + content;
    }
}

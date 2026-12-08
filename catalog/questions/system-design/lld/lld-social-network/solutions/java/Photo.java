/** A file name, shown with a photo tag. */
class Photo implements PostKind {
    @Override
    public boolean valid(String content) {
        return content.length() > 4 && !content.contains(" ") && (content.endsWith(".jpg") || content.endsWith(".png"));
    }

    @Override
    public String describe(String content) {
        return "[photo] " + content;
    }
}

/** One edit that can apply itself to a document and take itself back. */
interface Command {
    void apply(Document doc);

    void undo(Document doc);
}

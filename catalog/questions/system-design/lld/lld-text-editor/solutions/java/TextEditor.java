/** The class the tests call. It only passes calls along to the editor. */
class TextEditor {
    private final Editor editor = new Editor();

    public TextEditor() {
    }

    public boolean insert(String text) {
        return editor.insert(text);
    }

    public boolean backspace() {
        return editor.backspace();
    }

    public boolean move(int offset) {
        return editor.move(offset);
    }

    public String text() {
        return editor.doc.text();
    }

    public int cursor() {
        return editor.doc.cursor;
    }

    public String line(int n) {
        return editor.doc.line(n);
    }

    public int lineCount() {
        return editor.doc.lineCount();
    }

    public boolean undo() {
        return editor.undo();
    }

    public boolean redo() {
        return editor.redo();
    }

    public boolean select(int start, int end) {
        return editor.select(start, end);
    }

    public String selected() {
        return editor.selected();
    }

    public boolean copy() {
        return editor.copy();
    }

    public boolean cut() {
        return editor.cut();
    }

    public boolean paste() {
        return editor.paste();
    }

    public boolean upper() {
        return editor.upper();
    }

    public int replaceAll(String find, String replacement) {
        return editor.replaceAll(find, replacement);
    }
}

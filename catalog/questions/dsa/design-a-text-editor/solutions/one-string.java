class TextEditor {
    private String text = "";
    private int cursor = 0;  // how many letters are before the cursor

    public TextEditor() {}

    public void addText(String text) {
        String before = this.text.substring(0, cursor);
        String after = this.text.substring(cursor);
        this.text = before + text + after;
        int end = cursor + text.length();  // where the new letters stop
        cursor = end;
    }

    public int deleteText(int k) {
        int count = Math.min(k, cursor);
        String before = text.substring(0, cursor - count);
        String after = text.substring(cursor);
        text = before + after;
        cursor -= count;
        return count;
    }

    public String cursorLeft(int k) {
        cursor = Math.max(0, cursor - k);
        return recent();
    }

    public String cursorRight(int k) {
        cursor = Math.min(text.length(), cursor + k);
        return recent();
    }

    private String recent() {
        return text.substring(Math.max(0, cursor - 10), cursor);
    }
}

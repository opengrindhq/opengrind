class TextEditor {
    // Letters before the cursor and after it, each with the nearest letter at the end of the list.
    private final ArrayList<Character> left = new ArrayList<>();
    private final ArrayList<Character> right = new ArrayList<>();

    public TextEditor() {}

    public void addText(String text) {
        for (char c : text.toCharArray()) left.add(c);
    }

    public int deleteText(int k) {
        int count = Math.min(k, left.size());
        for (int i = 0; i < count; i++) left.remove(left.size() - 1);
        return count;
    }

    public String cursorLeft(int k) {
        for (int i = 0; i < k && !left.isEmpty(); i++) right.add(left.remove(left.size() - 1));
        return recent();
    }

    public String cursorRight(int k) {
        for (int i = 0; i < k && !right.isEmpty(); i++) left.add(right.remove(right.size() - 1));
        return recent();
    }

    private String recent() {
        StringBuilder sb = new StringBuilder();
        for (int i = Math.max(0, left.size() - 10); i < left.size(); i++) sb.append(left.get(i));
        return sb.toString();
    }
}

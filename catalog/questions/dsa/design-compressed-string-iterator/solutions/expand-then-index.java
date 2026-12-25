class StringIterator {
    private final String text;
    private int pos = 0;

    public StringIterator(String compressedString) {
        StringBuilder parts = new StringBuilder();
        int i = 0, n = compressedString.length();
        while (i < n) {
            char letter = compressedString.charAt(i++);
            int count = 0;
            while (i < n && Character.isDigit(compressedString.charAt(i))) {
                count = count * 10 + (compressedString.charAt(i++) - '0');
            }
            parts.append(String.valueOf(letter).repeat(count));
        }
        text = parts.toString();
    }

    public char next() {
        if (pos == text.length()) return ' ';
        pos++;
        return text.charAt(pos - 1);
    }

    public boolean hasNext() {
        return pos < text.length();
    }
}

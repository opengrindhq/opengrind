import java.util.ArrayList;

class StringIterator {
    // Each run: its letter and how many copies are left.
    private final ArrayList<Character> letters = new ArrayList<>();
    private final ArrayList<Long> left = new ArrayList<>();
    private int index = 0;  // the current run

    public StringIterator(String compressedString) {
        int i = 0, n = compressedString.length();
        while (i < n) {
            char letter = compressedString.charAt(i++);
            long count = 0;
            while (i < n && Character.isDigit(compressedString.charAt(i))) {
                count = count * 10 + (compressedString.charAt(i++) - '0');
            }
            letters.add(letter);
            left.add(count);
        }
    }

    private void passUsedUp() {
        while (index < left.size() && left.get(index) == 0) index++;
    }

    public char next() {
        passUsedUp();
        if (index == letters.size()) return ' ';
        left.set(index, left.get(index) - 1);
        return letters.get(index);
    }

    public boolean hasNext() {
        passUsedUp();
        return index < letters.size();
    }
}

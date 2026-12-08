/** The bytes that survive a crash. */
class Disk {
    private final StringBuilder data = new StringBuilder();

    void write(String text) {
        data.append(text);
    }

    String read() {
        return data.toString();
    }

    void truncate(int size) {
        data.setLength(size);
    }

    boolean damage(int index) {
        if (index < 0 || index >= data.length()) return false;
        data.setCharAt(index, data.charAt(index) == 'X' ? 'Y' : 'X');
        return true;
    }
}

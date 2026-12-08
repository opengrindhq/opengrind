/** Writes a record as length, check number, payload and a newline, and reads one back. */
class TextCodec implements RecordCodec {
    public String encode(String payload) {
        return payload.length() + ":" + checksum(payload) + ":" + payload + "\n";
    }

    public Frame decode(String data, int start) {
        int a = data.indexOf(':', start);
        if (a < 0) return null;
        int length = number(data.substring(start, a));
        int b = data.indexOf(':', a + 1);
        if (b < 0 || length < 0) return null;
        int total = number(data.substring(a + 1, b));
        int end = b + 1 + length;
        if (total < 0 || end >= data.length() || data.charAt(end) != '\n') return null;
        String payload = data.substring(b + 1, end);
        return checksum(payload) == total ? new Frame(payload, end + 1) : null;
    }

    private static int checksum(String text) {
        long sum = 0;
        for (int i = 0; i < text.length(); i++) {
            sum += (long) text.charAt(i) * (i + 1);
        }
        return (int) (sum % 65521);
    }

    private static int number(String text) {
        if (text.length() < 1 || text.length() > 9) return -1;
        for (int i = 0; i < text.length(); i++) {
            char c = text.charAt(i);
            if (c < '0' || c > '9') return -1;
        }
        return Integer.parseInt(text);
    }
}

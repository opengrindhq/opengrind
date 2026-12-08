/** One record to judge. A bad item is one whose amount could not be read. */
class Item {
    final String id;
    final String owner;
    final String category;
    final long cents;
    final int month;
    final boolean bad;

    Item(String id, String owner, String category, long cents, int month, boolean bad) {
        this.id = id;
        this.owner = owner;
        this.category = category;
        this.cents = cents;
        this.month = month;
        this.bad = bad;
    }

    /** A whole number is an optional minus and 1 to 18 digits. Returns null for anything else. */
    static Long parseCents(String text) {
        String digits = text.startsWith("-") ? text.substring(1) : text;
        if (digits.length() < 1 || digits.length() > 18) {
            return null;
        }
        for (int i = 0; i < digits.length(); i++) {
            char c = digits.charAt(i);
            if (c < '0' || c > '9') {
                return null;
            }
        }
        return Long.parseLong(text);
    }
}

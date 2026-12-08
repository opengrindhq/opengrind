/** A value that is not a container: null, true, false, an integer or a text, kept as its JSON text. */
class Scalar implements Value {
    final String text;

    Scalar(String text) {
        this.text = text;
    }

    /** The scalar for a JSON literal, or null if the text is not one. */
    static Scalar parse(String literal) {
        boolean ok = literal.equals("null") || literal.equals("true") || literal.equals("false")
                || isInteger(literal) || isText(literal);
        return ok ? new Scalar(literal) : null;
    }

    private static boolean isInteger(String s) {
        int start = s.startsWith("-") ? 1 : 0;
        if (start >= s.length()) {
            return false;
        }
        if (s.charAt(start) == '0') {
            return s.length() == 1;
        }
        for (int i = start; i < s.length(); i++) {
            if (s.charAt(i) < '0' || s.charAt(i) > '9') {
                return false;
            }
        }
        return true;
    }

    private static boolean isText(String s) {
        if (s.length() < 2 || s.charAt(0) != '"' || s.charAt(s.length() - 1) != '"') {
            return false;
        }
        for (int i = 1; i < s.length() - 1; i++) {
            if (s.charAt(i) == '"' || s.charAt(i) == 92) {
                return false;
            }
        }
        return true;
    }

    @Override
    public Value copy() {
        return this;
    }

    @Override
    public String render() {
        return text;
    }
}

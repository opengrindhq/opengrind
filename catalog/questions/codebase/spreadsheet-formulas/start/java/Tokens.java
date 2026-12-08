import java.util.ArrayList;
import java.util.List;

/** One piece of a formula. */
record Token(Token.Kind kind, String text) {
    enum Kind { NUMBER, NAME, RANGE, OPERATOR, OPEN, CLOSE, COMMA }
}

/** A formula that can't be read. */
class FormulaException extends Exception {
    FormulaException(String message) {
        super(message);
    }
}

/** Splits the text of a formula (without its leading =) into tokens. */
final class Tokens {
    private Tokens() {}

    private static boolean startsNumber(String text, int i) {
        char ch = text.charAt(i);
        if (Character.isDigit(ch) || ch == '.') return true;
        return ch == '-' && i + 1 < text.length() && Character.isDigit(text.charAt(i + 1));
    }

    private static int wordEnd(String text, int i) {
        while (i < text.length() && Character.isLetterOrDigit(text.charAt(i))) i++;
        return i;
    }

    static List<Token> tokenize(String text) throws FormulaException {
        List<Token> tokens = new ArrayList<>();
        int i = 0;
        while (i < text.length()) {
            char ch = text.charAt(i);
            if (Character.isWhitespace(ch)) {
                i++;
            } else if (startsNumber(text, i)) {
                int end = i + 1;
                while (end < text.length() && (Character.isDigit(text.charAt(end)) || text.charAt(end) == '.')) end++;
                tokens.add(new Token(Token.Kind.NUMBER, text.substring(i, end)));
                i = end;
            } else if (Character.isLetter(ch)) {
                int end = wordEnd(text, i);
                String word = text.substring(i, end).toUpperCase();
                if (end < text.length() && text.charAt(end) == ':') {
                    int secondEnd = wordEnd(text, end + 1);
                    tokens.add(new Token(Token.Kind.RANGE, word + ":" + text.substring(end + 1, secondEnd).toUpperCase()));
                    end = secondEnd;
                } else {
                    tokens.add(new Token(Token.Kind.NAME, word));
                }
                i = end;
            } else if ("+-*/".indexOf(ch) >= 0) {
                tokens.add(new Token(Token.Kind.OPERATOR, String.valueOf(ch)));
                i++;
            } else if (ch == '(') {
                tokens.add(new Token(Token.Kind.OPEN, "("));
                i++;
            } else if (ch == ')') {
                tokens.add(new Token(Token.Kind.CLOSE, ")"));
                i++;
            } else if (ch == ',') {
                tokens.add(new Token(Token.Kind.COMMA, ","));
                i++;
            } else {
                throw new FormulaException("unexpected '" + ch + "' at " + i);
            }
        }
        return tokens;
    }
}

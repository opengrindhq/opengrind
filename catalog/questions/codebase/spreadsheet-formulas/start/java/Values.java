import java.math.BigDecimal;
import java.math.RoundingMode;
import java.util.List;
import java.util.regex.Pattern;

/** What a cell holds once it is worked out: a number or an error. An empty cell is null. */
final class Value {
    final double number;
    final String error;

    private Value(double number, String error) {
        this.number = number;
        this.error = error;
    }

    static Value of(double number) {
        return new Value(number, null);
    }

    static Value error(String error) {
        return new Value(0, error);
    }

    boolean isError() {
        return error != null;
    }
}

/** The errors a cell can show, and how each value is shown. */
final class Values {
    static final Value REF = Value.error("#REF!");          // a reference to a cell that can't exist, like A0
    static final Value DIV_ZERO = Value.error("#DIV/0!");
    static final Value CYCLE = Value.error("#CYCLE!");      // the cell reads itself, directly or through other cells
    static final Value BAD = Value.error("#ERROR!");        // neither a number nor a formula we can read

    private static final Pattern NUMBER = Pattern.compile("[+-]?([0-9]+(\\.[0-9]*)?|\\.[0-9]+)");

    private Values() {}

    /** The number written in text, or null if text isn't a plain number. */
    static Double parseNumber(String text) {
        text = text.strip();
        if (!NUMBER.matcher(text).matches()) return null;
        return Double.parseDouble(text);
    }

    /**
     * The error a calculation over these items gives, or null if none of them is an error.
     * A loop wins over any other error, so every cell on a loop shows #CYCLE! whatever else it reads.
     * Otherwise the leftmost error wins.
     */
    static Value firstError(List<Value> items) {
        Value found = null;
        for (Value item : items) {
            if (item == CYCLE) return CYCLE;
            if (found == null && item.isError()) found = item;
        }
        return found;
    }

    /** The text a cell shows: "" when empty, whole numbers without a point, others to at most six places. */
    static String show(Value value) {
        if (value == null) return "";
        if (value.isError()) return value.error;
        if (Double.isNaN(value.number) || Double.isInfinite(value.number)) return BAD.error;
        String text = new BigDecimal(value.number).setScale(6, RoundingMode.HALF_EVEN).stripTrailingZeros().toPlainString();
        return text.equals("-0") ? "0" : text;
    }
}

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/** A cell's place in the sheet. Columns and rows count from 1. */
record Address(int column, int row) {}

/** Cell addresses like B7: letters for the column, then the row. */
final class Addresses {
    static final int MAX_COLUMN = 18278; // ZZZ
    static final int MAX_ROW = 1_000_000;

    private static final Pattern ADDRESS = Pattern.compile("([A-Z]{1,3})([1-9][0-9]{0,6})");

    private Addresses() {}

    /** A is 1, Z is 26, AA is 27. */
    static int columnNumber(String letters) {
        if (letters.length() == 2) return (letters.charAt(0) - 'A' + 1) * 26 + (letters.charAt(1) - 'A' + 1);
        int number = 0;
        for (char letter : letters.toCharArray()) {
            number = number * 26 + (letter - 'A');
        }
        return number + 1;
    }

    static String columnLetters(int number) {
        StringBuilder letters = new StringBuilder();
        while (number > 0) {
            int rest = (number - 1) % 26;
            letters.insert(0, (char) ('A' + rest));
            number = (number - 1) / 26;
        }
        return letters.toString();
    }

    /** The address of a cell inside the sheet, or null. */
    static Address parse(String name) {
        Matcher match = ADDRESS.matcher(name);
        if (!match.matches()) return null;
        int column = columnNumber(match.group(1));
        int row = Integer.parseInt(match.group(2));
        if (column > MAX_COLUMN || row > MAX_ROW) return null;
        return new Address(column, row);
    }

    static String name(int column, int row) {
        return columnLetters(column) + row;
    }

    /**
     * The names of every cell in the block with these two corners, column by column.
     * The corners may come in any order: B3:A1 is the same block as A1:B3.
     */
    static List<String> cellsBetween(Address first, Address last) {
        int left = Math.min(first.column(), last.column()), right = Math.max(first.column(), last.column());
        int top = Math.min(first.row(), last.row()), bottom = Math.max(first.row(), last.row());
        int width = right - left + 1;
        List<String> names = new ArrayList<>();
        for (int column = left; column < left + width; column++) {
            for (int row = top; row <= bottom; row++) names.add(name(column, row));
        }
        return names;
    }
}

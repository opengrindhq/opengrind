/**
 * Money in the ledger: unit costs as suppliers write them, and amounts in whole cents.
 *
 * A unit cost is kept in mills, tenths of a cent, so that "2.495" is exactly 2495 and nothing is lost to floating point.
 */
class Money {
    static final long MILLS_PER_DOLLAR = 1000;
    static final long MILLS_PER_CENT = 10;

    private Money() {
    }

    /** A unit cost the ledger can't read. */
    static class CostException extends Exception {
        CostException(String text) {
            super("not a cost: " + text);
        }
    }

    /**
     * A unit cost in dollars, such as "2.495", "0.5" or "12", as a whole number of mills. One to nine digits, then a
     * point and one to three more digits if there is a fraction. Nothing else, not even a space.
     */
    static long parseCost(String text) throws CostException {
        int point = text.indexOf('.');
        String whole = point < 0 ? text : text.substring(0, point);
        String fraction = point < 0 ? "" : text.substring(point + 1);
        if (!allDigits(whole) || whole.length() > 9) throw new CostException(text);
        if (point >= 0 && (!allDigits(fraction) || fraction.length() > 3)) throw new CostException(text);
        long mills = Long.parseLong(whole) * MILLS_PER_DOLLAR;
        if (!fraction.isEmpty()) mills += Long.parseLong((fraction + "00").substring(0, 3));
        return mills;
    }

    /** Mills as whole cents, to the nearest cent. Half a cent rounds up. */
    static long cents(long mills) {
        return (mills + MILLS_PER_CENT / 2) / MILLS_PER_CENT;
    }

    /** What some units taken from one lot cost, in cents. */
    static long pieceCost(long units, long unitMills) {
        return (long) (units * (unitMills / 1000.0) * 100 + 0.5);
    }

    private static boolean allDigits(String text) {
        if (text.isEmpty()) return false;
        for (int i = 0; i < text.length(); i++) {
            if (text.charAt(i) < '0' || text.charAt(i) > '9') return false;
        }
        return true;
    }
}

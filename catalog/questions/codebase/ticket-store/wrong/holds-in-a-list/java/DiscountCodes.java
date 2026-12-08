import java.util.HashMap;
import java.util.Map;

/** Discount codes, and what an amount comes to after one. */
class DiscountCodes {
    private final Map<String, Integer> percent = new HashMap<>(); // code -> percent off, 1 to 100

    /** Adds a code, or changes the percent of one already added. A blank code or a percent outside 1 to 100 is ignored. */
    void add(String code, int percentOff) {
        if (code.isEmpty() || percentOff < 1 || percentOff > 100) return;
        percent.put(code, percentOff);
    }

    /** The code's percent off, or 0 for no code or one we don't know. */
    int percentFor(String code) {
        return percent.getOrDefault(code, 0);
    }

    /** An amount in cents after the code's discount. The discount is rounded down to a whole cent. */
    int apply(String code, int amount) {
        return amount - amount * percentFor(code) / 100;
    }
}

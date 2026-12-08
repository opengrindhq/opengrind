import java.util.Map;

/** What one kind of item allows: its loan days and how a late return is fined. */
class LoanTerms {
    private static final Map<String, LoanTerms> TERMS = Map.of(
            "book", new LoanTerms(21, 10, 500),
            "dvd", new LoanTerms(7, 50, 1000));

    final int days;
    final int ratePerDay;
    final int cap;

    LoanTerms(int days, int ratePerDay, int cap) {
        this.days = days;
        this.ratePerDay = ratePerDay;
        this.cap = cap;
    }

    static LoanTerms of(String kind) {
        return TERMS.get(kind);
    }

    int fine(long lateDays) {
        if (lateDays <= 0) {
            return 0;
        }
        if (lateDays > cap / ratePerDay) {
            return cap;
        }
        return (int) (lateDays * ratePerDay);
    }
}

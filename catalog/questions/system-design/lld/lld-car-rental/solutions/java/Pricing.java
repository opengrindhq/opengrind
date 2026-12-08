import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The day rate of each class, then the rules in order, each adjusting the total. */
class Pricing {
    private final Map<String, Long> rates = new HashMap<>();
    private final WeekendRule weekend = new WeekendRule();
    private final LongStayRule longStay = new LongStayRule();
    private final List<PriceRule> rules = new ArrayList<>();

    Pricing() {
        rules.add(weekend);
        rules.add(longStay);
    }

    void setRate(String carClass, long centsPerDay) {
        if (centsPerDay >= 0) {
            rates.put(carClass, centsPerDay);
        }
    }

    void setWeekendPercent(int percent) {
        if (percent >= 0) {
            weekend.percent = percent;
        }
    }

    void setLongStay(int minDays, int percentOff) {
        if (minDays >= 1 && percentOff >= 0 && percentOff <= 100) {
            longStay.minDays = minDays;
            longStay.percentOff = percentOff;
        }
    }

    long quote(String carClass, int start, int end) {
        long rate = rates.getOrDefault(carClass, 0L);
        long total = (long) (end - start) * rate;
        for (PriceRule rule : rules) {
            total = rule.adjust(total, start, end, rate);
        }
        return total;
    }
}

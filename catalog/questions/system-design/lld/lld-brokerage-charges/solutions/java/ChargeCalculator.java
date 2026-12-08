import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;

/** The class the tests call. It checks each request and passes it to the rate card or a plan. */
class ChargeCalculator {
    static final long MAX_VALUE = 100_000_000_000L;
    static final long MAX_CENTS = 1_000_000_000L;
    private final RateCard card = new RateCard();
    private final Map<String, Plan> plans = new HashMap<>();
    private final Plan noPlan = new Plan();

    public ChargeCalculator() {
    }

    public boolean setPercent(String segment, String charge, long rate, long cap) {
        if (!named(segment, charge) || !isRate(rate) || cap < -1 || cap > MAX_CENTS) return false;
        FeeRule rule = new PercentFee(rate);
        card.put(segment, charge, cap == -1 ? rule : new CappedFee(rule, cap));
        return true;
    }

    public boolean setFlat(String segment, String charge, long cents) {
        if (!named(segment, charge) || !isCents(cents)) return false;
        card.put(segment, charge, new FlatFee(cents));
        return true;
    }

    public List<String> quote(String segment, String side, long value) {
        return price(segment, side, value, noPlan);
    }

    public boolean setSide(String segment, String charge, String side) {
        if (!side.equals("buy") && !side.equals("sell") && !side.equals("both")) return false;
        return card.restrict(segment, charge, side);
    }

    public boolean setTax(String segment, String charge, long rate, List<String> on) {
        if (!named(segment, charge) || !isRate(rate) || on.isEmpty()) return false;
        if (on.contains(charge) || new HashSet<>(on).size() != on.size()) return false;
        if (!card.comesBefore(segment, on, charge)) return false;
        card.put(segment, charge, new TaxFee(rate, on));
        return true;
    }

    public boolean planFlat(String plan, String segment, String charge, long cents) {
        if (plan.isEmpty() || !named(segment, charge) || !isCents(cents)) return false;
        plans.computeIfAbsent(plan, p -> new Plan()).flat(segment, charge, cents);
        return true;
    }

    public boolean planCap(String plan, String segment, String charge, long cents) {
        if (plan.isEmpty() || !named(segment, charge) || !isCents(cents)) return false;
        plans.computeIfAbsent(plan, p -> new Plan()).cap(segment, charge, cents);
        return true;
    }

    public List<String> quotePlan(String plan, String segment, String side, long value) {
        return price(segment, side, value, plans.getOrDefault(plan, noPlan));
    }

    private List<String> price(String segment, String side, long value, Plan plan) {
        if (!side.equals("buy") && !side.equals("sell")) return List.of();
        if (value < 1 || value > MAX_VALUE) return List.of();
        Breakdown breakdown = card.price(segment, side, value, plan);
        return breakdown == null ? List.of() : breakdown.text();
    }

    private static boolean named(String segment, String charge) {
        return !segment.isEmpty() && !charge.isEmpty() && !charge.equals("total");
    }

    private static boolean isRate(long rate) {
        return rate >= 0 && rate <= PercentFee.MILLION;
    }

    private static boolean isCents(long cents) {
        return cents >= 0 && cents <= MAX_CENTS;
    }
}

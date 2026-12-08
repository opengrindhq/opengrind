/** One named charge of a segment: its rule, and the side of the trade it applies to. */
class Charge {
    final String name;
    FeeRule rule;
    String side = "both";

    Charge(String name, FeeRule rule) {
        this.name = name;
        this.rule = rule;
    }

    boolean appliesTo(String tradeSide) {
        return side.equals("both") || side.equals(tradeSide);
    }
}

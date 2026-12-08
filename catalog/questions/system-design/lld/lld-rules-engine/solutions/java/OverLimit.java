import java.util.List;

/** Triggers when the amount is strictly above its limit. */
class OverLimit implements Rule {
    private final long limit;

    OverLimit(long limit) {
        this.limit = limit;
    }

    static OverLimit create(List<String> params) {
        if (params.size() != 1) {
            return null;
        }
        Long limit = Item.parseCents(params.get(0));
        return limit == null ? null : new OverLimit(limit);
    }

    @Override
    public String check(Item item, ItemStore items) {
        if (item.bad) {
            return Verdict.ERROR;
        }
        return item.cents > limit ? Verdict.TRIGGERED : Verdict.PASSED;
    }
}

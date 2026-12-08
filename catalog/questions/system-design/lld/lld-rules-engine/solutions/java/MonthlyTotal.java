import java.util.List;

/** Triggers when an owner's total for the record's month is strictly above its limit. */
class MonthlyTotal implements Rule {
    private final long limit;

    MonthlyTotal(long limit) {
        this.limit = limit;
    }

    static MonthlyTotal create(List<String> params) {
        if (params.size() != 1) {
            return null;
        }
        Long limit = Item.parseCents(params.get(0));
        return limit == null || limit < 0 ? null : new MonthlyTotal(limit);
    }

    @Override
    public String check(Item item, ItemStore items) {
        if (item.bad) {
            return Verdict.ERROR;
        }
        return items.total(item.owner, item.month) > limit ? Verdict.TRIGGERED : Verdict.PASSED;
    }
}

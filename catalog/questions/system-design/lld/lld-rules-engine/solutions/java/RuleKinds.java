import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The table of kinds: a name for each way of making a rule from parameters. */
class RuleKinds {
    private final Map<String, RuleFactory> factories = new LinkedHashMap<>();

    RuleKinds() {
        factories.put("over", OverLimit::create);
        factories.put("blocked", BlockedCategory::create);
        factories.put("monthly-total", MonthlyTotal::create);
    }

    Rule make(String kind, List<String> params) {
        RuleFactory factory = factories.get(kind);
        return factory == null ? null : factory.create(params);
    }
}

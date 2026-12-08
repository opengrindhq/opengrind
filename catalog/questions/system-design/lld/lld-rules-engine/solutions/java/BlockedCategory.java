import java.util.ArrayList;
import java.util.List;

/** Triggers when the category is exactly one of the blocked ones. */
class BlockedCategory implements Rule {
    private final List<String> categories;

    BlockedCategory(List<String> categories) {
        this.categories = categories;
    }

    static BlockedCategory create(List<String> params) {
        if (params.isEmpty()) {
            return null;
        }
        for (String p : params) {
            if (p.isEmpty()) {
                return null;
            }
        }
        return new BlockedCategory(new ArrayList<>(params));
    }

    @Override
    public String check(Item item, ItemStore items) {
        return categories.contains(item.category) ? Verdict.TRIGGERED : Verdict.PASSED;
    }
}

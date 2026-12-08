import java.util.LinkedHashSet;

class LeastRecentlyUsed implements Policy {
    public String victim(LinkedHashSet<String> byUse, LinkedHashSet<String> byAge) {
        return byUse.iterator().next();
    }
}

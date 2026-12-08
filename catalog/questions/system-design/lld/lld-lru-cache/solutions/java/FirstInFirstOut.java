import java.util.LinkedHashSet;

class FirstInFirstOut implements Policy {
    public String victim(LinkedHashSet<String> byUse, LinkedHashSet<String> byAge) {
        return byAge.iterator().next();
    }
}

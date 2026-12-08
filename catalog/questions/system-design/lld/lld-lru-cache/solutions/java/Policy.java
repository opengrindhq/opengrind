import java.util.LinkedHashSet;

/** Picks the key to drop. It reads the two orders and never changes them. */
interface Policy {
    String victim(LinkedHashSet<String> byUse, LinkedHashSet<String> byAge);
}

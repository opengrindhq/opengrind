import java.util.HashSet;
import java.util.Set;

/** Only fans on the list may hold, inside the window. */
class PresaleSale implements SaleRule {
    private final long opens;
    private final long closes;
    private final Set<String> fans = new HashSet<>();

    PresaleSale(long opens, long closes) {
        this.opens = opens;
        this.closes = closes;
    }

    public boolean allows(String fan, long at) {
        return at >= opens && at < closes && fans.contains(fan);
    }

    public boolean addFan(String fan) {
        return fans.add(fan);
    }
}

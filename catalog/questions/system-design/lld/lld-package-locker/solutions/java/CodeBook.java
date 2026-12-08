import java.util.HashMap;
import java.util.Map;

/** Issues codes and says which ticket each working code opens. */
class CodeBook {
    private final Map<String, Ticket> byCode = new HashMap<>();
    private int next = 1001;

    void issue(Ticket ticket) {
        ticket.code = String.valueOf(next);
        next++;
        byCode.put(ticket.code, ticket);
    }

    Ticket lookup(String code) {
        return byCode.get(code);
    }

    void revoke(Ticket ticket) {
        byCode.remove(ticket.code);
    }
}

import java.util.LinkedHashMap;
import java.util.Map;

/** One show: its sections and the rule of its sale. */
class Show {
    final String name;
    final Map<String, Section> sections = new LinkedHashMap<>();
    SaleRule sale = new OpenToAll();

    Show(String name) {
        this.name = name;
    }

    long revenue() {
        long total = 0;
        for (Section section : sections.values()) {
            total += (long) section.soldCount() * section.price;
        }
        return total;
    }
}

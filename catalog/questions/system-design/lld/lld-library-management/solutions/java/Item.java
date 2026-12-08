import java.util.ArrayList;
import java.util.List;

/** One title the library owns, with its copies and the members waiting for it. */
class Item {
    final String id;
    final String title;
    final LoanTerms terms;
    final List<Copy> copies = new ArrayList<>();
    final List<Member> queue = new ArrayList<>();

    Item(String id, String title, LoanTerms terms) {
        this.id = id;
        this.title = title;
        this.terms = terms;
    }
}

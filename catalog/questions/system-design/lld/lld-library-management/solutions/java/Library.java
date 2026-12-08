import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Library {
    private final Circulation circulation = new Circulation();

    public Library() {
    }

    public String addItem(String title, String kind, int copies) {
        Item item = circulation.addItem(title, kind, copies);
        return item == null ? "" : item.id;
    }

    public String addMember(String name) {
        Member member = circulation.addMember(name);
        return member == null ? "" : member.id;
    }

    public String checkout(String member, String item, long at) {
        Copy copy = circulation.checkout(member, item, at);
        return copy == null ? "" : copy.id;
    }

    public String returnCopy(String copy, long at) {
        Member member = circulation.returnCopy(copy, at);
        return member == null ? "" : member.id;
    }

    public int available(String item) {
        return circulation.available(item);
    }

    public List<String> loansOf(String member) {
        return circulation.loansOf(member);
    }

    public long dueDate(String copy) {
        return circulation.dueDate(copy);
    }

    public int fine(String copy, long at) {
        return circulation.fine(copy, at);
    }

    public int owed(String member) {
        return circulation.owed(member);
    }

    public int pay(String member, int cents) {
        return circulation.pay(member, cents);
    }

    public int reserve(String member, String item) {
        return circulation.reserve(member, item);
    }

    public boolean cancelReservation(String member, String item) {
        return circulation.cancelReservation(member, item);
    }

    public List<String> heldFor(String member) {
        return circulation.heldFor(member);
    }

    public int queueLength(String item) {
        return circulation.queueLength(item);
    }
}

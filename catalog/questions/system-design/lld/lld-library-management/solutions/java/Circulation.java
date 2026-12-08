import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** All the lending rules in one place: who holds which copy, who waits, and what is owed. */
class Circulation {
    static final int MAX_LOANS = 3;
    static final int MAX_COPIES = 50;

    private final Map<String, Item> items = new LinkedHashMap<>();
    private final Map<String, Member> members = new LinkedHashMap<>();
    private final Map<String, Copy> copies = new LinkedHashMap<>();

    Item addItem(String title, String kind, int count) {
        LoanTerms terms = LoanTerms.of(kind);
        if (title.isEmpty() || terms == null || count < 1 || count > MAX_COPIES) {
            return null;
        }
        Item item = new Item("I-" + (items.size() + 1), title, terms);
        for (int number = 1; number <= count; number++) {
            Copy copy = new Copy(item.id + "/" + number, item);
            item.copies.add(copy);
            copies.put(copy.id, copy);
        }
        items.put(item.id, item);
        return item;
    }

    Member addMember(String name) {
        if (name.isEmpty()) {
            return null;
        }
        Member member = new Member("M-" + (members.size() + 1), name);
        members.put(member.id, member);
        return member;
    }

    Copy checkout(String memberId, String itemId, long at) {
        Member member = members.get(memberId);
        Item item = items.get(itemId);
        if (member == null || item == null || member.loans.size() >= MAX_LOANS || holds(member, item)) {
            return null;
        }
        Copy copy = heldCopy(member, item);
        if (copy == null) {
            for (Copy c : item.copies) {
                if (c.borrower == null && c.heldFor == null) {
                    copy = c;
                    break;
                }
            }
        }
        if (copy == null) {
            return null;
        }
        copy.heldFor = null;
        copy.borrower = member;
        copy.due = at + item.terms.days;
        member.loans.add(copy);
        return copy;
    }

    Member returnCopy(String copyId, long at) {
        Copy copy = copies.get(copyId);
        if (copy == null || copy.borrower == null) {
            return null;
        }
        Member member = copy.borrower;
        member.owed += copy.item.terms.fine(at - copy.due);
        member.loans.remove(copy);
        copy.borrower = null;
        copy.due = 0;
        release(copy);
        return member;
    }

    int available(String itemId) {
        Item item = items.get(itemId);
        if (item == null) {
            return 0;
        }
        int count = 0;
        for (Copy copy : item.copies) {
            if (copy.borrower == null && copy.heldFor == null) {
                count++;
            }
        }
        return count;
    }

    List<String> loansOf(String memberId) {
        List<String> out = new ArrayList<>();
        Member member = members.get(memberId);
        if (member != null) {
            for (Copy copy : member.loans) {
                out.add(copy.id);
            }
        }
        return out;
    }

    long dueDate(String copyId) {
        Copy copy = copies.get(copyId);
        return copy == null || copy.borrower == null ? -1 : copy.due;
    }

    int fine(String copyId, long at) {
        Copy copy = copies.get(copyId);
        if (copy == null || copy.borrower == null) {
            return -1;
        }
        return copy.item.terms.fine(at - copy.due);
    }

    int owed(String memberId) {
        Member member = members.get(memberId);
        return member == null ? 0 : member.owed;
    }

    int pay(String memberId, int cents) {
        Member member = members.get(memberId);
        if (member == null || cents <= 0) {
            return -1;
        }
        member.owed -= Math.min(cents, member.owed);
        return member.owed;
    }

    int reserve(String memberId, String itemId) {
        Member member = members.get(memberId);
        Item item = items.get(itemId);
        if (member == null || item == null || available(itemId) > 0) {
            return 0;
        }
        if (holds(member, item) || item.queue.contains(member) || heldCopy(member, item) != null) {
            return 0;
        }
        item.queue.add(member);
        return item.queue.size();
    }

    boolean cancelReservation(String memberId, String itemId) {
        Member member = members.get(memberId);
        Item item = items.get(itemId);
        if (member == null || item == null) {
            return false;
        }
        if (item.queue.remove(member)) {
            return true;
        }
        Copy copy = heldCopy(member, item);
        if (copy == null) {
            return false;
        }
        release(copy);
        return true;
    }

    List<String> heldFor(String memberId) {
        List<String> out = new ArrayList<>();
        Member member = members.get(memberId);
        if (member == null) {
            return out;
        }
        for (Item item : items.values()) {
            for (Copy copy : item.copies) {
                if (copy.borrower == null && copy.heldFor == member) {
                    out.add(copy.id);
                }
            }
        }
        return out;
    }

    int queueLength(String itemId) {
        Item item = items.get(itemId);
        return item == null ? 0 : item.queue.size();
    }

    private boolean holds(Member member, Item item) {
        for (Copy copy : member.loans) {
            if (copy.item == item) {
                return true;
            }
        }
        return false;
    }

    private Copy heldCopy(Member member, Item item) {
        for (Copy copy : item.copies) {
            if (copy.borrower == null && copy.heldFor == member) {
                return copy;
            }
        }
        return null;
    }

    private void release(Copy copy) {
        List<Member> queue = copy.item.queue;
        copy.heldFor = queue.isEmpty() ? null : queue.remove(0);
    }
}

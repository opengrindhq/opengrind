import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** Checks each request, records failures, and makes the money move as a balanced pair. */
class Payments {
    static final long MOST = 9_000_000_000_000_000L; // paisa in all the wallets together, far below where a long wraps

    private final Wallets wallets;
    private final Ledger ledger;
    private final Set<String> done = new HashSet<>();
    private final List<String> failed = new ArrayList<>();
    private final Map<String, Pending> pending = new HashMap<>();
    private long held = 0;

    Payments(Wallets wallets, Ledger ledger) {
        this.wallets = wallets;
        this.ledger = ledger;
    }

    boolean topUp(String walletId, String card, long paisa) {
        Wallet wallet = wallets.find(walletId);
        if (wallet == null || !wallet.cards.contains(card) || paisa <= 0 || paisa > MOST - held) {
            return false;
        }
        ledger.post(List.of(
                new Entry("card:" + card, -paisa, "to " + walletId + " " + paisa),
                new Entry(walletId, paisa, "topup " + paisa + " " + card)));
        wallet.change(paisa);
        held += paisa;
        return true;
    }

    private String check(String source, String target, long paisa, String ref) {
        if (ref.isEmpty()) {
            return "bad-ref";
        }
        if (done.contains(ref)) {
            return "duplicate";
        }
        Wallet src = wallets.find(source);
        Wallet dst = wallets.find(target);
        String reason = "";
        if (src == null || dst == null) {
            reason = "no-wallet";
        } else if (src == dst) {
            reason = "same-wallet";
        } else if (paisa <= 0) {
            reason = "bad-amount";
        } else if (src.balance < paisa) {
            reason = "insufficient";
        }
        if (!reason.isEmpty()) {
            failed.add(ref + " " + reason);
        }
        return reason;
    }

    private void apply(String source, String target, long paisa, String ref) {
        ledger.post(List.of(
                new Entry(source, -paisa, "out " + paisa + " " + target + " " + ref),
                new Entry(target, paisa, "in " + paisa + " " + source + " " + ref)));
        wallets.find(source).change(-paisa);
        wallets.find(target).change(paisa);
        done.add(ref);
    }

    String transfer(String source, String target, long paisa, String ref) {
        String reason = check(source, target, paisa, ref);
        if (!reason.isEmpty()) {
            return reason;
        }
        apply(source, target, paisa, ref);
        return "ok";
    }

    String beginTransfer(String thread, String source, String target, long paisa, String ref) {
        if (pending.containsKey(thread)) {
            return "busy";
        }
        String reason = check(source, target, paisa, ref);
        if (!reason.isEmpty()) {
            return reason;
        }
        pending.put(thread, new Pending(source, target, paisa, ref, wallets.find(source).version));
        return "started";
    }

    String commitTransfer(String thread) {
        Pending p = pending.remove(thread);
        if (p == null) {
            return "no-pending";
        }
        if (wallets.find(p.source).version != p.version) {
            return "conflict";
        }
        if (done.contains(p.ref)) {
            return "duplicate";
        }
        apply(p.source, p.target, p.paisa, p.ref);
        return "ok";
    }

    List<String> failures() {
        return new ArrayList<>(failed);
    }

    boolean booksBalance() {
        if (ledger.total() != 0) {
            return false;
        }
        for (Wallet wallet : wallets.all()) {
            if (ledger.sumOf(wallet.id) != wallet.balance) {
                return false;
            }
        }
        return true;
    }
}

/** A card is in, and the machine waits for its PIN. */
class AwaitingPin implements SessionState {
    public String name() {
        return "awaiting-pin";
    }

    public boolean insertCard(Session session, Account card) {
        return false;
    }

    public boolean enterPin(Session session, String pin) {
        Account card = session.account;
        if (card.checkPin(pin)) {
            session.moveTo(new Ready(), card);
            return true;
        }
        if (card.kept) {
            session.moveTo(new Idle(), null);
        }
        return false;
    }

    public boolean eject(Session session) {
        session.moveTo(new Idle(), null);
        return true;
    }

    public boolean ready() {
        return false;
    }
}

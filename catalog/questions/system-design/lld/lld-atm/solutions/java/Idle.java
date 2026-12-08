/** No card in the machine. */
class Idle implements SessionState {
    public String name() {
        return "idle";
    }

    public boolean insertCard(Session session, Account card) {
        if (card == null || card.kept) {
            return false;
        }
        session.moveTo(new AwaitingPin(), card);
        return true;
    }

    public boolean enterPin(Session session, String pin) {
        return false;
    }

    public boolean eject(Session session) {
        return false;
    }

    public boolean ready() {
        return false;
    }
}

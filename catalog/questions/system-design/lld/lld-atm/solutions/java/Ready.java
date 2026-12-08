/** The right PIN is in, so transactions may run. */
class Ready implements SessionState {
    public String name() {
        return "ready";
    }

    public boolean insertCard(Session session, Account card) {
        return false;
    }

    public boolean enterPin(Session session, String pin) {
        return false;
    }

    public boolean eject(Session session) {
        session.moveTo(new Idle(), null);
        return true;
    }

    public boolean ready() {
        return true;
    }
}

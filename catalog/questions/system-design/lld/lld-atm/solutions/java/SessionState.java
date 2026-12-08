/** How one state of a session answers each card action. */
interface SessionState {
    String name();

    boolean insertCard(Session session, Account card);

    boolean enterPin(Session session, String pin);

    boolean eject(Session session);

    boolean ready();
}

/** Meets the request of one exact user. */
class UserIs implements Condition {
    private final String user;

    private UserIs(String user) {
        this.user = user;
    }

    /** Null if the user is empty. */
    static UserIs of(String user) {
        return user.isEmpty() ? null : new UserIs(user);
    }

    @Override
    public boolean test(Context context) {
        return user.equals(context.user);
    }
}

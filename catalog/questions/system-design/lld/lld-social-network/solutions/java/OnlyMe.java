/** Nobody but the author may see the post. */
class OnlyMe implements Audience {
    @Override
    public boolean allows(User viewer, User author) {
        return false;
    }
}

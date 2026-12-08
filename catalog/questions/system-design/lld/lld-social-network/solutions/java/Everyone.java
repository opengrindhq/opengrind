/** Anyone may see the post. */
class Everyone implements Audience {
    @Override
    public boolean allows(User viewer, User author) {
        return true;
    }
}

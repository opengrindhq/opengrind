/** Nobody but the owner may look. */
class OnlyMe implements Visibility {
    @Override
    public boolean allows(String viewer, String owner, Relationships relationships) {
        return false;
    }
}

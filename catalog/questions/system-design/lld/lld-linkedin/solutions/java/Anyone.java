/** Any member may look. */
class Anyone implements Visibility {
    @Override
    public boolean allows(String viewer, String owner, Relationships relationships) {
        return true;
    }
}

/** Only members connected to the owner may look. */
class ConnectionsOnly implements Visibility {
    @Override
    public boolean allows(String viewer, String owner, Relationships relationships) {
        return relationships.connected(viewer, owner);
    }
}

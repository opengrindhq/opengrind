/** Everything known about one check at the moment it is made. */
class Request {
    final String user;
    final String resource;
    final String action;
    final long at;
    final String owner;

    Request(String user, String resource, String action, long at, String owner) {
        this.user = user;
        this.resource = resource;
        this.action = action;
        this.at = at;
        this.owner = owner;
    }
}

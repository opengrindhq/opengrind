/** Holds when the resource has an owner and the owner is the one asking. */
class OwnerOnly implements Condition {
    public boolean holds(Request request) {
        return !request.owner.isEmpty() && request.owner.equals(request.user);
    }
}

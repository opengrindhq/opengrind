/** One physical copy: on the shelf, on loan to a member, or held for a member. */
class Copy {
    final String id;
    final Item item;
    Member borrower = null;
    Member heldFor = null;
    long due = 0;

    Copy(String id, Item item) {
        this.id = id;
        this.item = item;
    }
}

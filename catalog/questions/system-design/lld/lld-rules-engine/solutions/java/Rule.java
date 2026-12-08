/** One configured way of judging a record. */
interface Rule {
    /** Returns a Verdict word for this record, given every record present. */
    String check(Item item, ItemStore items);
}

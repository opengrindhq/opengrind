/** One subscriber following one topic: where its copies go, and how they enter. */
class Subscription {
    final Mailbox mailbox;
    final DeliveryMode mode;

    Subscription(Mailbox mailbox, DeliveryMode mode) {
        this.mailbox = mailbox;
        this.mode = mode;
    }

    void deliver(Message message) {
        mode.deliver(mailbox, message);
    }
}

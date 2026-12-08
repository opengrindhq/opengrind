/** How a message enters a subscriber's mailbox. */
interface DeliveryMode {
    void deliver(Mailbox mailbox, Message message);
}

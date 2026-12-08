/** Keeps only the newest waiting message of each topic. */
class LatestOnly implements DeliveryMode {
    @Override
    public void deliver(Mailbox mailbox, Message message) {
        mailbox.replace(message);
    }
}

/** Queues every message. */
class EveryMessage implements DeliveryMode {
    @Override
    public void deliver(Mailbox mailbox, Message message) {
        mailbox.offer(message);
    }
}

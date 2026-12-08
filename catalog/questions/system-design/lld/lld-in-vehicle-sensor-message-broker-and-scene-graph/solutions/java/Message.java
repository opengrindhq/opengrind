/** One reading on one topic. */
class Message {
    final String topic;
    final long seq;
    final long value;

    Message(String topic, long seq, long value) {
        this.topic = topic;
        this.seq = seq;
        this.value = value;
    }

    String text() {
        return topic + ":" + seq + ":" + value;
    }
}

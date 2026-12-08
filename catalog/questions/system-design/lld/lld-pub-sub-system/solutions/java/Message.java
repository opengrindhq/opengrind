/** One published message: the topic it went to and its body. */
class Message {
    final String topic;
    final String body;

    Message(String topic, String body) {
        this.topic = topic;
        this.body = body;
    }

    String text() {
        return topic + ":" + body;
    }
}

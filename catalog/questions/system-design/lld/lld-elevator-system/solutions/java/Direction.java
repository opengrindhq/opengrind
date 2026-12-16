/** Which way a car goes. The value is the word a caller reads. */
enum Direction {
    UP("up"),
    DOWN("down"),
    IDLE("idle");

    final String value;

    Direction(String value) {
        this.value = value;
    }
}

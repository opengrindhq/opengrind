/** One way to reach a user, and how many of its next attempts will fail. */
class Channel {
    final String name;
    final boolean interrupts;
    int failuresLeft = 0;

    Channel(String name, boolean interrupts) {
        this.name = name;
        this.interrupts = interrupts;
    }

    void failNext(int count) {
        failuresLeft = count;
    }

    boolean attempt() {
        if (failuresLeft > 0) {
            failuresLeft--;
            return false;
        }
        return true;
    }
}

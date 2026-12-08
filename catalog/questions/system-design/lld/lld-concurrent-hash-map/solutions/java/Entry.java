/** One key and its value, as it sits in a bucket. */
class Entry {
    final String key;
    int value;

    Entry(String key, int value) {
        this.key = key;
        this.value = value;
    }
}

/** A transfer a thread has checked but not yet made, with the source version it saw. */
class Pending {
    final String source;
    final String target;
    final long paisa;
    final String ref;
    final long version;

    Pending(String source, String target, long paisa, String ref, long version) {
        this.source = source;
        this.target = target;
        this.paisa = paisa;
        this.ref = ref;
        this.version = version;
    }
}

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class BloomFilter {
    private final Filter filter;

    public BloomFilter(int bits, int hashes) {
        filter = new Filter(bits, hashes);
    }

    public boolean add(String item) {
        return filter.add(item) > 0;
    }

    public boolean mightContain(String item) {
        return filter.mightContain(item);
    }

    public int bitsSet() {
        return filter.bitsSet();
    }

    public boolean beginAdd(String thread, String item) {
        return filter.begin(thread, item);
    }

    public int finishAdd(String thread) {
        return filter.finish(thread);
    }

    public int retries() {
        return filter.retries();
    }

    public int falseAlarmPpm() {
        return filter.falseAlarmPpm();
    }

    public int suggestHashes(int bits, int items) {
        return Sizing.suggestHashes(bits, items);
    }

    public boolean setHashing(String name) {
        return filter.setHashing(name);
    }
}

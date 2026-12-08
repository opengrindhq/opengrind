/** One whole number from 0 up to the limit, at position 0. */
class CounterField implements Field {
    static final long LIMIT = 1000000000000000L;

    private long value;

    CounterField() {
        this(0L);
    }

    private CounterField(long value) {
        this.value = value;
    }

    @Override
    public long size() {
        return 1;
    }

    @Override
    public String read(long position, long count) {
        if (position != 0 || count <= 0) {
            return "";
        }
        return String.valueOf(value);
    }

    @Override
    public boolean write(long position, String data) {
        if (position != 0) {
            return false;
        }
        Long parsed = WholeNumber.parse(data, false);
        if (parsed == null) {
            return false;
        }
        value = parsed;
        return true;
    }

    @Override
    public long increment(long delta) {
        if (delta < -LIMIT || delta > LIMIT) {
            return -1;
        }
        long following = value + delta;
        if (following < 0 || following > LIMIT) {
            return -1;
        }
        value = following;
        return following;
    }

    @Override
    public Field copy() {
        return new CounterField(value);
    }
}

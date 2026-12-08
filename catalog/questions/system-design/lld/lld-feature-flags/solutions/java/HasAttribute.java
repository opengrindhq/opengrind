/** Meets the requests that carry one exact detail. */
class HasAttribute implements Condition {
    private final String key;
    private final String value;

    private HasAttribute(String key, String value) {
        this.key = key;
        this.value = value;
    }

    /** Null if the key or the value is empty. */
    static HasAttribute of(String key, String value) {
        return key.isEmpty() || value.isEmpty() ? null : new HasAttribute(key, value);
    }

    @Override
    public boolean test(Context context) {
        return value.equals(context.attribute(key));
    }
}

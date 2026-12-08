/** Makes an empty field from its kind's name. The one place that knows the names. */
class FieldKinds {
    static Field make(String kind) {
        switch (kind) {
            case "text":
                return new TextField();
            case "counter":
                return new CounterField();
            case "list":
                return new ListField();
            default:
                return null;
        }
    }
}

/** Anything a JSON document is made of. */
interface Value {
    Value copy();

    String render();
}

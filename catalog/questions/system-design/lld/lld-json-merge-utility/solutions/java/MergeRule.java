/** One way of combining a base value and an update value found at the same path. */
interface MergeRule {
    Value combine(Value base, Value update, Merger merger, String path);
}

class Solution {
    public List<String> validStrings(int n) {
        List<String> result = new ArrayList<>();
        extend(n, new StringBuilder(), result);
        return result;
    }

    private void extend(int n, StringBuilder prefix, List<String> result) {
        if (prefix.length() == n) {
            result.add(prefix.toString());
            return;
        }
        prefix.append('1');
        extend(n, prefix, result);
        prefix.deleteCharAt(prefix.length() - 1);
        // A zero may start the string or follow a one, never another zero.
        if (prefix.length() == 0 || prefix.charAt(prefix.length() - 1) == '1') {
            prefix.append('0');
            extend(n, prefix, result);
            prefix.deleteCharAt(prefix.length() - 1);
        }
    }
}

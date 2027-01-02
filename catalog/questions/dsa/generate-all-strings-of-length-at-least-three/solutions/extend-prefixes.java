class Solution {
    public List<String> allStrings(char[] chars) {
        List<String> result = new ArrayList<>();
        boolean[] used = new boolean[chars.length];
        extend(chars, used, new StringBuilder(), result);
        return result;
    }

    private void extend(char[] chars, boolean[] used, StringBuilder current, List<String> result) {
        if (current.length() >= 3) {
            String word = current.toString();
            result.add(word);
        }
        for (int i = 0; i < chars.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            current.append(chars[i]);
            extend(chars, used, current, result);
            current.deleteCharAt(current.length() - 1);
            used[i] = false;
        }
    }
}

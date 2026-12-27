class Solution {
    public List<String> shortestUniquePrefix(List<String> words) {
        int n = words.size();
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> words.get(a).compareTo(words.get(b)));
        String[] ordered = new String[n];
        for (int pos = 0; pos < n; pos++) {
            ordered[pos] = words.get(order[pos]);
        }
        String[] result = new String[n];
        for (int pos = 0; pos < n; pos++) {
            String word = ordered[pos];
            int before = pos > 0 ? sharedLength(ordered[pos - 1], word) : 0;
            int after = pos + 1 < n ? sharedLength(word, ordered[pos + 1]) : 0;
            int longest = Math.max(before, after);
            int i = order[pos];
            result[i] = word.substring(0, longest + 1);
        }
        return new ArrayList<>(Arrays.asList(result));
    }

    private static int sharedLength(String a, String b) {
        int length = 0;
        while (length < a.length() && length < b.length() && a.charAt(length) == b.charAt(length)) {
            length++;
        }
        return length;
    }
}

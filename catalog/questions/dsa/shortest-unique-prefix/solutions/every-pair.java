class Solution {
    public List<String> shortestUniquePrefix(List<String> words) {
        int n = words.size();
        List<String> result = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            String word = words.get(i);
            int[] shared = new int[n];
            int longest = 0;
            for (int j = 0; j < n; j++) {
                if (j != i) {
                    shared[j] = sharedLength(word, words.get(j));
                }
                longest = Math.max(longest, shared[j]);
            }
            result.add(word.substring(0, longest + 1));
        }
        return result;
    }

    private static int sharedLength(String a, String b) {
        int length = 0;
        while (length < a.length() && length < b.length() && a.charAt(length) == b.charAt(length)) {
            length++;
        }
        return length;
    }
}

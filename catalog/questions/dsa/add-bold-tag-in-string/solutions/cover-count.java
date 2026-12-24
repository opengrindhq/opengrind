class Solution {
    public String addBoldTag(String s, String[] words) {
        int n = s.length();
        // Each match adds one to the change where it starts and takes one away just past its end.
        int[] change = new int[n + 1];
        for (String word : words) {
            int length = word.length();
            for (int start = 0; start + length <= n; start++) {
                int end = start + length;
                boolean matched = s.startsWith(word, start);
                if (matched) {
                    change[start]++;
                    change[end]--;
                }
            }
        }
        // A character is covered while at least one match is open over it.
        boolean[] covered = new boolean[n];
        int count = 0;
        for (int i = 0; i < n; i++) {
            count += change[i];
            covered[i] = count > 0;
        }
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < n; i++) {
            // Tags go only at the edges of a covered part, so matches that overlap or touch share one pair.
            boolean opens = covered[i] && (i == 0 || !covered[i - 1]);
            boolean closes = covered[i] && (i == n - 1 || !covered[i + 1]);
            if (opens) result.append("<b>");
            result.append(s.charAt(i));
            if (closes) result.append("</b>");
        }
        return result.toString();
    }
}

class Solution {
    public String addBoldTag(String s, String[] words) {
        int n = s.length();
        // Each word occurrence adds one to the count where it starts and takes one away just past its end.
        int[] change = new int[n + 1];
        for (String word : words) {
            int length = word.length();
            for (int start = 0; start + length <= n; start++) {
                if (s.startsWith(word, start)) {
                    change[start]++;
                    change[start + length]--;
                }
            }
        }
        // A character is bold while some occurrence covers it.
        boolean[] covered = new boolean[n];
        int count = 0;
        for (int i = 0; i < n; i++) {
            count += change[i];
            covered[i] = count > 0;
        }
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < n; i++) {
            // A run of covered characters gets one pair of tags, so touching parts merge.
            if (covered[i] && (i == 0 || !covered[i - 1])) result.append("<b>");
            result.append(s.charAt(i));
            if (covered[i] && (i == n - 1 || !covered[i + 1])) result.append("</b>");
        }
        return result.toString();
    }
}

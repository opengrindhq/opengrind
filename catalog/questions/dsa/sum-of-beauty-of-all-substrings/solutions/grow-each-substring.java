class Solution {
    public int beautySum(String s) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[26];
            for (int end = start; end < n; end++) {
                char letter = s.charAt(end);
                counts[letter - 'a']++;
                int most = 0, least = Integer.MAX_VALUE;
                for (int c : counts) {
                    if (c > 0) {
                        most = Math.max(most, c);
                        least = Math.min(least, c);
                    }
                }
                int beauty = most - least;
                total += beauty;
            }
        }
        return total;
    }
}

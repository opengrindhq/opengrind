class Solution {
    public int minSegments(String s) {
        int best = Integer.MAX_VALUE;
        for (char letter = 'a'; letter <= 'z'; letter++) {
            StringBuilder sb = new StringBuilder();
            for (char ch : s.toCharArray()) {
                if (ch != letter) sb.append(ch);
            }
            String t = sb.toString();
            int[] last = new int[26];
            Arrays.fill(last, -1);
            int count = 0, start = 0;
            for (int i = 0; i < t.length(); i++) {
                int c = t.charAt(i) - 'a';
                if (last[c] >= start) {
                    count++;
                    start = i;
                }
                last[c] = i;
            }
            if (!t.isEmpty()) count++;
            best = Math.min(best, count);
        }
        return best;
    }
}

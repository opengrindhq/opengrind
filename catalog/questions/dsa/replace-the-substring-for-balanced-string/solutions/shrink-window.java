class Solution {
    public int balancedString(String s) {
        int n = s.length(), target = n / 4;
        String letters = "QWER";
        int[] count = new int[128];
        int[] surplus = new int[128];
        int[] inside = new int[128];
        for (char c : s.toCharArray()) count[c]++;
        boolean any = false;
        for (char c : letters.toCharArray()) {
            if (count[c] > target) {
                surplus[c] = count[c] - target;
                any = true;
            }
        }
        if (!any) return 0;
        int best = n, left = 0;
        for (int right = 0; right < n; right++) {
            inside[s.charAt(right)]++;
            while (true) {
                boolean covered = true;
                for (char c : letters.toCharArray()) {
                    if (inside[c] < surplus[c]) covered = false;
                }
                if (!covered) break;
                best = Math.min(best, right - left + 1);
                inside[s.charAt(left)]--;
                left++;
            }
        }
        return best;
    }
}

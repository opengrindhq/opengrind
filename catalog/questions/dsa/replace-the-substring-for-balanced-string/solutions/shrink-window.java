class Solution {
    public int balancedString(String s) {
        int n = s.length(), target = n / 4;
        String letters = "QWER";
        int[] count = new int[128];
        int[] surplus = new int[128];
        int[] inside = new int[128];
        for (char ch : s.toCharArray()) count[ch]++;
        // How many extra copies of each over-used letter the overwritten stretch has to hold.
        boolean any = false;
        for (char letter : letters.toCharArray()) {
            int have = count[letter];
            int extra = have - target;
            if (extra > 0) {
                surplus[letter] = extra;
                any = true;
            }
        }
        if (!any) return 0;
        int best = n, left = 0;
        for (int right = 0; right < n; right++) {
            char ch = s.charAt(right);
            inside[ch]++;
            while (true) {
                int length = right - left + 1;
                // Extra copies the window still lacks, over all the over-used letters.
                int missing = 0;
                for (char c : letters.toCharArray()) missing += Math.max(0, surplus[c] - inside[c]);
                if (missing > 0) break;
                best = Math.min(best, length);
                char dropped = s.charAt(left);
                inside[dropped]--;
                left++;
            }
        }
        return best;
    }
}

class Solution {
    public int takeCharacters(String s, int k) {
        int n = s.length();
        int[] total = new int[3];
        for (int i = 0; i < n; i++) total[s.charAt(i) - 'a']++;
        if (total[0] < k || total[1] < k || total[2] < k) return -1;
        int[] allowed = {total[0] - k, total[1] - k, total[2] - k};
        int[] counts = new int[3];
        int left = 0, widest = 0;
        for (int right = 0; right < n; right++) {
            int i = s.charAt(right) - 'a';
            counts[i]++;
            // The untaken middle may not hold more than total - k of any letter.
            while (counts[i] > allowed[i]) {
                counts[s.charAt(left) - 'a']--;
                left++;
            }
            widest = Math.max(widest, right - left + 1);
        }
        return n - widest;
    }
}

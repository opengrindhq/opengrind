class Solution {
    public int minRepeats(String s, int n) {
        int[] freq = new int[26];
        for (int i = 0; i < s.length(); i++) freq[s.charAt(i) - 'a']++;
        List<Integer> counts = new ArrayList<>();
        int hi = 1;
        for (int c : freq) {
            if (c > 0) {
                counts.add(c);
                hi = Math.max(hi, c);
            }
        }
        int lo = 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            long length = 0;
            for (int c : counts) length += (c + mid - 1) / mid;
            if (length <= n) hi = mid; else lo = mid + 1;
        }
        return lo;
    }
}

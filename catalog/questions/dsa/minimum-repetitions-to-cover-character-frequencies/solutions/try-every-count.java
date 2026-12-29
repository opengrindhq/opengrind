class Solution {
    public int minRepeats(String s, int n) {
        int[] freq = new int[26];
        for (int i = 0; i < s.length(); i++) freq[s.charAt(i) - 'a']++;
        List<Integer> counts = new ArrayList<>();
        for (int c : freq) {
            if (c > 0) counts.add(c);
        }
        int x = 1;
        while (true) {
            // With x equal copies, one copy needs each letter's count divided by x, rounded up.
            long length = 0;
            for (int c : counts) {
                int share = (c + x - 1) / x;
                length += share;
            }
            if (length <= n) return x;
            x++;
        }
    }
}

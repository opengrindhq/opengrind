class Solution {
    public String originalDigits(String s) {
        int[] c = new int[26];
        for (char ch : s.toCharArray()) c[ch - 'a']++;
        int[] cnt = new int[10];
        // Zero, two, four, six and eight each have a letter that no other digit word uses.
        cnt[0] = c['z' - 'a'];
        cnt[2] = c['w' - 'a'];
        cnt[4] = c['u' - 'a'];
        cnt[6] = c['x' - 'a'];
        cnt[8] = c['g' - 'a'];
        // The rest share letters with those words, so the shared letters come out first.
        cnt[1] = c['o' - 'a'] - cnt[0] - cnt[2] - cnt[4];
        cnt[3] = c['h' - 'a'] - cnt[8];
        cnt[5] = c['f' - 'a'] - cnt[4];
        cnt[7] = c['s' - 'a'] - cnt[6];
        cnt[9] = c['i' - 'a'] - cnt[5] - cnt[6] - cnt[8];
        StringBuilder out = new StringBuilder();
        for (int d = 0; d < 10; d++) {
            for (int i = 0; i < cnt[d]; i++) out.append((char) ('0' + d));
        }
        return out.toString();
    }
}

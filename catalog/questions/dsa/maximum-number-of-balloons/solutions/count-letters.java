class Solution {
    public int maxNumberOfBalloons(String text) {
        int[] cnt = new int[26];
        for (char ch : text.toCharArray()) {
            cnt[ch - 'a']++;
        }
        // One copy needs one b, a and n, and two l and two o. The letter that runs out first sets the limit.
        int copies = cnt['b' - 'a'];
        copies = Math.min(copies, cnt['a' - 'a']);
        copies = Math.min(copies, cnt['n' - 'a']);
        copies = Math.min(copies, cnt['l' - 'a'] / 2);
        copies = Math.min(copies, cnt['o' - 'a'] / 2);
        return copies;
    }
}

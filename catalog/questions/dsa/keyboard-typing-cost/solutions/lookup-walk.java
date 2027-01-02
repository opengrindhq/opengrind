class Solution {
    public int keyboardTypingCost(String keyboard, String message) {
        int[] pos = new int[26];
        for (int i = 0; i < 26; i++) pos[keyboard.charAt(i) - 'a'] = i;
        int cur = 0, total = 0;
        for (int k = 0; k < message.length(); k++) {
            int nxt = pos[message.charAt(k) - 'a'];
            int cost = Math.abs(nxt - cur);
            total += cost;
            cur = nxt;
        }
        return total;
    }
}

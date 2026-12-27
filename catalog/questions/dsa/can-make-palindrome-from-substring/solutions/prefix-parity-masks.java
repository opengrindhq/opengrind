class Solution {
    public List<Boolean> canMakePaliQueries(String s, int[][] queries) {
        // masks[i] has one bit for each letter: 1 when that letter is odd among the first i letters.
        int[] masks = new int[s.length() + 1];
        for (int i = 0; i < s.length(); i++) {
            int bit = 1 << (s.charAt(i) - 'a');
            masks[i + 1] = masks[i] ^ bit;
        }
        List<Boolean> answer = new ArrayList<>();
        for (int[] query : queries) {
            int left = query[0], right = query[1], k = query[2];
            int before = masks[left];
            int through = masks[right + 1];
            int differ = before ^ through;
            int odd = Integer.bitCount(differ);
            int changes = odd / 2;
            answer.add(changes <= k);
        }
        return answer;
    }
}

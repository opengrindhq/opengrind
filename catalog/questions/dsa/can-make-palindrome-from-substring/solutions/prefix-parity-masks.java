class Solution {
    public List<Boolean> canMakePaliQueries(String s, int[][] queries) {
        // masks[i] has bit c set when letter c has an odd count in s[0..i-1].
        int[] masks = new int[s.length() + 1];
        for (int i = 0; i < s.length(); i++) masks[i + 1] = masks[i] ^ (1 << (s.charAt(i) - 'a'));
        List<Boolean> answer = new ArrayList<>();
        for (int[] q : queries) {
            int odd = Integer.bitCount(masks[q[1] + 1] ^ masks[q[0]]);
            answer.add(odd / 2 <= q[2]);
        }
        return answer;
    }
}

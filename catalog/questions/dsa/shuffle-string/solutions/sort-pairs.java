import java.util.Arrays;

class Solution {
    public String restoreString(String s, int[] indices) {
        // Each pair is a new position and its letter, so sorting puts the positions in order.
        int[][] pairs = new int[s.length()][];
        for (int i = 0; i < s.length(); i++) {
            pairs[i] = new int[] {indices[i], s.charAt(i)};
        }
        Arrays.sort(pairs, (a, b) -> Integer.compare(a[0], b[0]));
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < pairs.length; i++) {
            char letter = (char) pairs[i][1];
            out.append(letter);
        }
        return out.toString();
    }
}

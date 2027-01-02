import java.util.Arrays;

class Solution {
    public int maxLength(String[] strings) {
        int[] lengths = new int[strings.length];
        for (int i = 0; i < strings.length; i++) {
            lengths[i] = strings[i].length();
        }
        int[] ordered = lengths.clone();
        Arrays.sort(ordered);
        int longest = ordered[ordered.length - 1];  // smallest first, so the largest length is last
        return longest;
    }
}

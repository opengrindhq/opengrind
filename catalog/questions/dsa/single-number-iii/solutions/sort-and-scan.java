import java.util.Arrays;

class Solution {
    public int[] singleNumber(int[] nums) {
        int[] s = nums.clone();
        Arrays.sort(s); // equal values now sit side by side
        int[] out = new int[2];
        int found = 0;
        int i = 0;
        while (i < s.length) {
            int value = s[i];
            if (i + 1 < s.length && s[i + 1] == value) {
                i += 2; // a pair: skip both
            } else {
                out[found++] = value; // the next box differs, or there is none
                i += 1;
            }
        }
        return out;
    }
}

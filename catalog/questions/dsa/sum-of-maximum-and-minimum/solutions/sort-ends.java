import java.util.Arrays;

class Solution {
    public int sumMaxMin(int[] arr) {
        int[] s = arr.clone();
        Arrays.sort(s);
        return s[0] + s[s.length - 1];
    }
}
